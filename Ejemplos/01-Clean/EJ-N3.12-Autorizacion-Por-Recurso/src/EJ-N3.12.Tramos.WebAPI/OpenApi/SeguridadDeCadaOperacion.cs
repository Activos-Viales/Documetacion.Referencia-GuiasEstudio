using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Transformer de operación: en cada operación que pide sesión, agrega el requisito «Sesion» y la respuesta 401; en
/// la que además pide una política por nivel, la respuesta 403. Sigue la misma regla que la API: todo pide sesión (la
/// política de respaldo de Program.cs) salvo lo marcado con AllowAnonymous. Así el documento dice, operación por
/// operación, lo mismo que la API exige.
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

        var politicas = context.Description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>()
            .Select(a => a.Policy).Where(p => p is not null).Distinct().ToList();
        if (politicas.Count > 0)
            operation.Responses.TryAdd("403", new OpenApiResponse
            {
                Description = $"Identificado, sin permiso: el nivel de la cuenta no cumple {string.Join(" y ", politicas)}.",
            });
        return Task.CompletedTask;
    }
}
