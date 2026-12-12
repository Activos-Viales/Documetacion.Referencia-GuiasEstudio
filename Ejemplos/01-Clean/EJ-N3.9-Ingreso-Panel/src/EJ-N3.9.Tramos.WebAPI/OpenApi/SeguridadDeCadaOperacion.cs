using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Transformer de operación: en cada operación que pide sesión, agrega el requisito «Sesion» y la respuesta 401.
/// Sigue la misma regla que la API: todo pide sesión (la política por omisión de Program.cs) salvo lo marcado con
/// AllowAnonymous. Así el documento dice, operación por operación, lo mismo que la API exige.
/// </summary>
internal sealed class SeguridadDeCadaOperacion : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        if (context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            return Task.CompletedTask;   // pública a propósito: sin requisito y sin 401

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(EsquemaDeCookie.Nombre, context.Document)] = [],
        });

        operation.Responses ??= new OpenApiResponses();
        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Sin identificar: falta la cookie de sesión o no es válida." });
        return Task.CompletedTask;
    }
}
