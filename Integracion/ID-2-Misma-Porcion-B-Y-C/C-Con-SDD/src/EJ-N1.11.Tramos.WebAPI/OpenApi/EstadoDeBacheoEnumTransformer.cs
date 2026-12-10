using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Declara en el documento el <c>enum</c> de la propiedad <c>estado</c> de <see cref="BacheoRespuesta"/> con los valores
/// del Domain (R-11), como <see cref="SuperficieEnumTransformer"/> hace con la superficie.
/// </summary>
internal sealed class EstadoDeBacheoEnumTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        if (context.JsonTypeInfo.Type != typeof(BacheoRespuesta) || schema.Properties is null)
            return Task.CompletedTask;

        foreach (var (nombre, propiedad) in schema.Properties)
        {
            if (nombre != "estado" || propiedad is not OpenApiSchema estado)
                continue;
            estado.Enum = [.. Enum.GetNames<EstadoDeBacheo>().Select(n => (JsonNode)JsonValue.Create(n))];
        }
        return Task.CompletedTask;
    }
}
