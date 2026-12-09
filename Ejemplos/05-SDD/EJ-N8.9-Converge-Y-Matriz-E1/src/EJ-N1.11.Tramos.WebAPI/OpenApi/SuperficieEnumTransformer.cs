using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Declara en el documento el <c>enum</c> de la propiedad <c>superficie</c> con los valores del Domain (R-13): el DTO
/// la tipa como texto para poder informar todos los errores de forma juntos (R-03).
/// </summary>
internal sealed class SuperficieEnumTransformer : IOpenApiSchemaTransformer
{
    private static readonly Type[] TiposConSuperficie = [typeof(AltaDeTramoPedido), typeof(TramoRespuesta)];

    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        if (!TiposConSuperficie.Contains(context.JsonTypeInfo.Type) || schema.Properties is null)
            return Task.CompletedTask;

        foreach (var (nombre, propiedad) in schema.Properties)
        {
            if (nombre != "superficie" || propiedad is not OpenApiSchema superficie)
                continue;
            superficie.Enum = [.. Enum.GetNames<Superficie>().Select(n => (JsonNode)JsonValue.Create(n))];
        }
        return Task.CompletedTask;
    }
}
