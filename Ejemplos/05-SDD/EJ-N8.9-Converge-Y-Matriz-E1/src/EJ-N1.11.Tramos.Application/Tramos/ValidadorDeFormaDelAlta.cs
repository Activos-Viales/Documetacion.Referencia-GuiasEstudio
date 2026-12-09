using Tramos.Domain;

namespace Tramos.Application;

/// <summary>
/// Paso 1 del alta, la forma del pedido (400, FR-008). Decide qué es «mal formado» una sola vez, en el centro, para
/// que se pruebe sin base ni pantalla (R-03).
/// </summary>
public static class ValidadorDeFormaDelAlta
{
    public static string MensajeSuperficie { get; } =
        $"La superficie es obligatoria y debe ser una de: {string.Join(", ", Enum.GetNames<Superficie>())}.";

    public const string MensajeCodigoObligatorio = "El código es obligatorio.";
    public const string MensajeProgresivaInicialObligatoria = "La progresiva inicial es obligatoria.";
    public const string MensajeProgresivaFinalObligatoria = "La progresiva final es obligatoria.";

    /// <summary>Devuelve el pedido con sus valores tipados, o todos los motivos de forma juntos.</summary>
    public static FormaDelAlta Validar(PedidoDeAlta pedido)
    {
        var motivos = new List<MotivoDeRechazo>();

        if (string.IsNullOrWhiteSpace(pedido.Codigo))
            motivos.Add(new MotivoDeRechazo(Campos.Codigo, MensajeCodigoObligatorio));

        // Palabra exacta del catálogo: ni Enum.TryParse (acepta "0" y, sin distinguir mayúsculas, "pavimentada")
        // ni recorte (R-04).
        var superficie = Enum.GetNames<Superficie>().Contains(pedido.Superficie, StringComparer.Ordinal)
            ? Enum.Parse<Superficie>(pedido.Superficie!)
            : (Superficie?)null;
        if (superficie is null)
            motivos.Add(new MotivoDeRechazo(Campos.Superficie, MensajeSuperficie));

        if (pedido.ProgresivaInicial is null)
            motivos.Add(new MotivoDeRechazo(Campos.ProgresivaInicial, MensajeProgresivaInicialObligatoria));
        if (pedido.ProgresivaFinal is null)
            motivos.Add(new MotivoDeRechazo(Campos.ProgresivaFinal, MensajeProgresivaFinalObligatoria));

        return motivos.Count > 0
            ? new FormaDelAlta(null, motivos)
            : new FormaDelAlta(
                new PedidoBienFormado(pedido.Codigo!, superficie!.Value, pedido.ProgresivaInicial!.Value, pedido.ProgresivaFinal!.Value),
                []);
    }
}

/// <summary>Un pedido con todos sus datos presentes y la superficie del catálogo. El código todavía no está validado.</summary>
public sealed record PedidoBienFormado(string Codigo, Superficie Superficie, decimal ProgresivaInicial, decimal ProgresivaFinal);

public sealed record FormaDelAlta(PedidoBienFormado? Pedido, IReadOnlyList<MotivoDeRechazo> Motivos)
{
    public bool EsValida => Pedido is not null;
}
