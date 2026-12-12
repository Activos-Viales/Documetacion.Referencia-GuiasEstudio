using Tramos.Domain;

namespace Tramos.Application;

/// <summary>Cómo terminó un alta. La WebAPI sólo lo traduce: 201, 400 o 422 (R-03).</summary>
public abstract record ResultadoDeAlta
{
    private ResultadoDeAlta()
    {
    }

    /// <summary>El tramo quedó guardado.</summary>
    public sealed record Aceptado(Tramo Tramo) : ResultadoDeAlta;

    /// <summary>El pedido no tiene la forma del contrato; las reglas no llegaron a evaluarse (FR-008).</summary>
    public sealed record MalFormado(IReadOnlyList<MotivoDeRechazo> Motivos) : ResultadoDeAlta;

    /// <summary>El pedido tiene buena forma pero incumple reglas del alta; vienen todas juntas (CA-2.7).</summary>
    public sealed record ReglasIncumplidas(IReadOnlyList<MotivoDeRechazo> Motivos) : ResultadoDeAlta;
}
