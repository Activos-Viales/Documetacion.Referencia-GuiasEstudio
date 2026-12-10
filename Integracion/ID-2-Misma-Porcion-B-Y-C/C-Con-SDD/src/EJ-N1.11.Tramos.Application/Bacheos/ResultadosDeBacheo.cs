using Tramos.Domain;

namespace Tramos.Application;

/// <summary>Cómo terminó un alta de bacheo. La WebAPI sólo lo traduce: 201, 400 o 422 (R-02).</summary>
public abstract record ResultadoDeAltaDeBacheo
{
    private ResultadoDeAltaDeBacheo()
    {
    }

    /// <summary>El bacheo quedó guardado.</summary>
    public sealed record Aceptado(FichaDeBacheo Ficha) : ResultadoDeAltaDeBacheo;

    /// <summary>El pedido no tiene la forma del contrato; las reglas no llegaron a evaluarse (CA-2.9).</summary>
    public sealed record MalFormado(IReadOnlyList<MotivoDeRechazo> Motivos) : ResultadoDeAltaDeBacheo;

    /// <summary>El pedido tiene buena forma pero incumple reglas del alta; vienen todas juntas (CA-2.8).</summary>
    public sealed record ReglasIncumplidas(IReadOnlyList<MotivoDeRechazo> Motivos) : ResultadoDeAltaDeBacheo;
}

/// <summary>
/// Cómo terminó una modificación de un bacheo (corregir el área, marcarlo reparado). La WebAPI sólo lo traduce: 200,
/// 400, 404 o 422. Orden: forma, existencia, reglas (R-02).
/// </summary>
public abstract record ResultadoDeModificacionDeBacheo
{
    private ResultadoDeModificacionDeBacheo()
    {
    }

    /// <summary>La modificación quedó guardada; el bacheo como quedó.</summary>
    public sealed record Aceptado(FichaDeBacheo Ficha) : ResultadoDeModificacionDeBacheo;

    /// <summary>El pedido no tiene la forma del contrato; no se buscó el bacheo.</summary>
    public sealed record MalFormado(IReadOnlyList<MotivoDeRechazo> Motivos) : ResultadoDeModificacionDeBacheo;

    /// <summary>No existe un bacheo con ese identificador.</summary>
    public sealed record NoEncontrado : ResultadoDeModificacionDeBacheo;

    /// <summary>El cambio incumple reglas del bacheo; no se guardó nada.</summary>
    public sealed record ReglasIncumplidas(IReadOnlyList<MotivoDeRechazo> Motivos) : ResultadoDeModificacionDeBacheo;

    /// <summary>Traduce lo que hizo el repositorio al resultado del caso de uso.</summary>
    internal static ResultadoDeModificacionDeBacheo Desde(ResultadoDeModificacion resultado) => resultado switch
    {
        ResultadoDeModificacion.Modificado modificado => new Aceptado(modificado.Ficha),
        ResultadoDeModificacion.Rechazado rechazado => new ReglasIncumplidas(rechazado.Motivos),
        ResultadoDeModificacion.NoEncontrado => new NoEncontrado(),
        _ => throw new InvalidOperationException($"Resultado de modificación desconocido: {resultado}."),
    };
}
