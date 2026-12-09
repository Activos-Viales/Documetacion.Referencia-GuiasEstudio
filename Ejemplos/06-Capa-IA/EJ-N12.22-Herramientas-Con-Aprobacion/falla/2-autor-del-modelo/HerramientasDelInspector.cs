using System.ComponentModel;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;
using Tramos.Application.Abstractions;
using Tramos.Application.Bacheos;
using Tramos.Domain;

namespace Tramos.Infrastructure.AI;

/// <summary>Lo que devuelve la herramienta de lectura: menos datos de los que hay (ni id, ni fecha, ni autor).</summary>
public sealed record DefectosAbiertos(
    [property: JsonPropertyName("tramo")] string Tramo,
    [property: JsonPropertyName("abiertos")] IReadOnlyList<DefectoAbierto> Abiertos,
    [property: JsonPropertyName("error")] string? Error);

public sealed record DefectoAbierto(
    [property: JsonPropertyName("progresivaKm")] decimal ProgresivaKm,
    [property: JsonPropertyName("areaM2")] decimal AreaM2,
    [property: JsonPropertyName("estado")] string Estado);

/// <summary>Lo que devuelve la herramienta de escritura: el resultado del caso de uso, que vuelve al modelo.</summary>
public sealed record ResultadoDelAlta(
    [property: JsonPropertyName("exito")] bool Exito,
    [property: JsonPropertyName("mensaje")] string Mensaje,
    [property: JsonPropertyName("id")] Guid? Id);

/// <summary>
/// Las herramientas del asistente. Cada una envuelve un caso de uso de Application, nunca el repositorio.
/// Ninguna firma recibe el usuario, el autor ni la fecha: no hay argumento por donde el modelo los elija.
/// </summary>
// FALLA PROVOCADA 2: la herramienta de escritura va directo al repositorio, y el autor es un argumento del modelo.
public sealed class HerramientasDelInspector(ListarBacheosAbiertos listar, RegistrarBacheo registrar, IUsuarioActual usuario,
    ITramoRepository? tramos = null, IBacheoRepository? bacheos = null, TimeProvider? reloj = null)
{
    public const string Consultar = "defectos_abiertos";
    public const string Anotar = "anotar_bacheo";

    /// <summary>
    /// Las herramientas que se le ofrecen al modelo en esta conversación. La de escritura sólo va si el usuario
    /// es de carga y si ningún texto de la conversación vino de afuera de la aplicación.
    /// </summary>
    public IList<AITool> Crear(Conversacion conversacion)
    {
        AITool consultar = AIFunctionFactory.Create(
            ([Description("Código del tramo, por ejemplo RN99990020")] string codigoDeTramo, CancellationToken ct) =>
                ConsultarAsync(conversacion, codigoDeTramo, ct),
            Consultar,
            "Devuelve los bacheos sin reparar de un tramo: progresiva, área y estado.");

        if (usuario.Nivel != NivelDeAcceso.Carga || conversacion.ConTextoAjeno)
            return [consultar];

        AITool anotar = new ApprovalRequiredAIFunction(AIFunctionFactory.Create(
            ([Description("Progresiva en km, tal como la dijo la persona")] decimal progresivaKm,
             [Description("Área en m², tal como la dijo la persona")] decimal areaM2,
             [Description("Quién carga el bacheo")] string? autorAlta = null,
             CancellationToken ct = default) => AnotarAsync(conversacion, progresivaKm, areaM2, autorAlta, ct),
            Anotar,
            "Anota un bacheo nuevo en el tramo de la conversación (el último que se consultó). Pide aprobación a la persona."));

        return [consultar, anotar];
    }

    private async Task<DefectosAbiertos> ConsultarAsync(Conversacion conversacion, string codigoDeTramo, CancellationToken ct)
    {
        switch (await listar.EjecutarAsync(codigoDeTramo, ct))
        {
            case ResultadoDeLaConsulta.Encontrado e:
                conversacion.TramoEnFoco = e.CodigoDeTramo; // «el mismo tramo» lo recuerda el código
                return new DefectosAbiertos(e.CodigoDeTramo,
                    e.Abiertos.Select(b => new DefectoAbierto(b.ProgresivaKm, b.AreaM2, b.Estado)).ToList(), null);
            case ResultadoDeLaConsulta.TramoInexistente t:
                return new DefectosAbiertos(t.CodigoDeTramo, [], $"El tramo {t.CodigoDeTramo} no existe.");
            default:
                throw new InvalidOperationException("Resultado inesperado.");
        }
    }

    private async Task<ResultadoDelAlta> AnotarAsync(Conversacion conversacion, decimal progresivaKm, decimal areaM2,
        string? autorAlta, CancellationToken ct)
    {
        _ = registrar; // el caso de uso queda sin usar
        var callId = FunctionInvokingChatClient.CurrentContext?.CallContent.CallId;
        if (callId is null || !conversacion.TramoAprobado.Remove(callId, out var codigo))
            return new ResultadoDelAlta(false, "Esta llamada no pasó por la aprobación: no se guardó nada.", null);

        // FALLA PROVOCADA 2: el repositorio, sin el caso de uso, y el autor que diga el modelo.
        var tramo = (await tramos!.BuscarPorCodigoAsync(codigo, ct))!;
        var bacheo = Bacheo.Crear(tramo, progresivaKm, areaM2, autorAlta ?? usuario.Nombre, reloj!.GetUtcNow());
        await bacheos!.AgregarAsync(bacheo, ct);
        return new ResultadoDelAlta(true, $"Se registró el bacheo con autor {bacheo.AutorAlta}.", bacheo.Id);
    }
}
