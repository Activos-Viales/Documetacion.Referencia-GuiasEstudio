using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tramos.WebAPI.OpenApi;

/// <summary>Declara en el documento el esquema de seguridad <c>Bearer</c> (JWT) y lo pide en todo el documento.</summary>
internal sealed class EsquemaBearerTransformer : IOpenApiDocumentTransformer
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
            Description = "JWT HS256. Claim `sub`: identificador de la persona (autor del alta). Claim `role`: `carga` o `consulta`.",
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(Nombre, document)] = [],
        });
        return Task.CompletedTask;
    }
}
