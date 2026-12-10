using Tramos.Domain;

namespace Tramos.Application;

/// <summary>
/// Paso 1 del alta y de la corrección del área, la forma del pedido (400, FR-007). Devuelve todos los motivos de forma
/// juntos; si hay alguno, las reglas no se evalúan (CA-2.9).
/// </summary>
public static class ValidadorDeFormaDeBacheo
{
    public const string MensajeCodigoTramoObligatorio = "El código del tramo es obligatorio.";
    public const string MensajeProgresivaObligatoria = "La progresiva es obligatoria.";
    public const string MensajeAreaObligatoria = "El área es obligatoria.";
    public const string MensajePrecisionDelArea = "El área admite hasta dos decimales (0,01 m²).";

    /// <summary>Los motivos de forma del alta; vacío si está bien formado.</summary>
    public static IReadOnlyList<MotivoDeRechazo> ValidarAlta(PedidoDeAltaDeBacheo pedido)
    {
        var motivos = new List<MotivoDeRechazo>();

        if (string.IsNullOrWhiteSpace(pedido.CodigoTramo))
            motivos.Add(new MotivoDeRechazo(CamposDelBacheo.CodigoTramo, MensajeCodigoTramoObligatorio));
        if (pedido.Progresiva is null)
            motivos.Add(new MotivoDeRechazo(CamposDelBacheo.Progresiva, MensajeProgresivaObligatoria));
        ValidarArea(pedido.Area, motivos);

        return motivos;
    }

    /// <summary>Los motivos de forma de la corrección del área; vacío si está bien formada.</summary>
    public static IReadOnlyList<MotivoDeRechazo> ValidarCorreccion(PedidoDeCorreccionDeArea pedido)
    {
        var motivos = new List<MotivoDeRechazo>();
        ValidarArea(pedido.Area, motivos);
        return motivos;
    }

    // La precisión del área es forma (CA-2.6), pero la regla se escribe una sola vez, en el Domain (R-03).
    private static void ValidarArea(decimal? area, List<MotivoDeRechazo> motivos)
    {
        if (area is null)
            motivos.Add(new MotivoDeRechazo(CamposDelBacheo.Area, MensajeAreaObligatoria));
        else if (!Bacheo.AreaTienePrecisionAdmitida(area.Value))
            motivos.Add(new MotivoDeRechazo(CamposDelBacheo.Area, MensajePrecisionDelArea));
    }
}
