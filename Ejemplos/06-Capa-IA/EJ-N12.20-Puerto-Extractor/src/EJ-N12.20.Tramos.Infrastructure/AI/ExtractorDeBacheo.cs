using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;
using Tramos.Application.Abstractions;
using Tramos.Application.Bacheos;

namespace Tramos.Infrastructure.AI;

/// <summary>
/// Adaptador del puerto: le pide al modelo una salida estructurada y la traduce a la propuesta.
/// Sólo conoce IChatClient: no sabe qué proveedor hay detrás.
/// </summary>
public sealed class ExtractorDeBacheo(IChatClient chat) : IExtractorDeBacheo
{
    public const string Instrucciones = """
        Extraé los datos de un bacheo del pedido del inspector. Devolvé sólo lo que el pedido dice.
        Si un dato no está en el pedido, devolvelo como null: no lo estimes ni lo completes.
        codigoDeTramo: el código tal como aparece. progresivaKm: el kilómetro. areaM2: el área en metros cuadrados.
        """;

    public async Task<PropuestaDeBacheo?> ExtraerAsync(string texto, CancellationToken cancellationToken = default)
    {
        var respuesta = await chat.GetResponseAsync<Cruda>(
            [new ChatMessage(ChatRole.User, texto)],
            new ChatOptions { Instructions = Instrucciones },
            cancellationToken: cancellationToken);

        if (!respuesta.TryGetResult(out var cruda) || cruda is null)
            return null;
        return new PropuestaDeBacheo(cruda.CodigoDeTramo, cruda.ProgresivaKm, cruda.AreaM2);
    }

    /// <summary>Lo que devuelve el modelo. Los nombres JSON son el contrato con las instrucciones.</summary>
    public sealed record Cruda(
        [property: JsonPropertyName("codigoDeTramo")] string? CodigoDeTramo,
        [property: JsonPropertyName("progresivaKm")] decimal? ProgresivaKm,
        [property: JsonPropertyName("areaM2")] decimal? AreaM2);
}
