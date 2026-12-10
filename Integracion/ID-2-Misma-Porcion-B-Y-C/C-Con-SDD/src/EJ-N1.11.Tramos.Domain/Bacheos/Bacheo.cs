using System.Globalization;

namespace Tramos.Domain;

/// <summary>
/// Bache reparable sobre un tramo existente, ubicado por su progresiva en kilómetros y con su área en metros
/// cuadrados. La fecha y el autor del alta y de la modificación no son parte del Domain: los asigna la persistencia
/// (R-07, R-08).
/// </summary>
public sealed class Bacheo
{
    public const decimal AreaMaxima = 9999999.99m;

    public const string MensajePrecisionDeProgresiva = "La progresiva admite hasta tres decimales (precisión de un metro).";
    public const string MensajeAreaNoPositiva = "El área debe ser mayor que cero.";
    public const string MensajeAreaMaxima = "El área no puede superar 9999999,99 m².";
    public const string MensajeYaReparado = "El bacheo ya está reparado.";

    // Coma decimal sin depender de una cultura instalada: el contenedor puede correr con globalización invariante (R-14).
    private static readonly NumberFormatInfo ComaDecimal =
        NumberFormatInfo.ReadOnly(new NumberFormatInfo { NumberDecimalSeparator = "," });

    public Guid Id { get; private set; }

    /// <summary>El código del tramo sobre el que está (R-05).</summary>
    public CodigoDeTramo Tramo { get; private set; } = null!;

    public decimal Progresiva { get; private set; }
    public decimal Area { get; private set; }
    public EstadoDeBacheo Estado { get; private set; }

    // Para EF Core: rehidrata desde la base sin volver a validar.
    private Bacheo()
    {
    }

    /// <summary>
    /// Crea un bacheo <see cref="EstadoDeBacheo.Detectado"/> sobre el tramo o devuelve todos los motivos que incumple,
    /// nunca sólo el primero (CA-2.8). No lanza por reglas.
    /// </summary>
    /// <exception cref="ArgumentException">El área tiene más de dos decimales: la forma (400) debió frenarlo (R-03).</exception>
    public static CreacionDeBacheo Crear(Tramo tramo, decimal progresiva, decimal area)
    {
        ArgumentNullException.ThrowIfNull(tramo);
        ExigirPrecisionDelArea(area);

        var motivos = new List<MotivoDeRechazo>();
        if (progresiva < tramo.ProgresivaInicial || progresiva > tramo.ProgresivaFinal)
            motivos.Add(new MotivoDeRechazo(CamposDelBacheo.Progresiva, MensajeFueraDelTramo(tramo)));
        // Por el valor y no por decimal.Scale, como en el tramo: 4.2500 tiene tres decimales significativos.
        if (progresiva % 0.001m != 0)
            motivos.Add(new MotivoDeRechazo(CamposDelBacheo.Progresiva, MensajePrecisionDeProgresiva));
        motivos.AddRange(ValidarArea(area));

        if (motivos.Count > 0)
            return new CreacionDeBacheo(null, motivos);

        return new CreacionDeBacheo(new Bacheo
        {
            Id = Guid.CreateVersion7(),
            Tramo = tramo.Codigo,
            Progresiva = progresiva,
            Area = area,
            Estado = EstadoDeBacheo.Detectado,
        }, []);
    }

    /// <summary>
    /// Las reglas del área: mayor que cero y hasta <see cref="AreaMaxima"/>. Application la usa también cuando el tramo
    /// no existe, para informar todos los motivos juntos (R-04).
    /// </summary>
    public static IReadOnlyList<MotivoDeRechazo> ValidarArea(decimal area)
    {
        var motivos = new List<MotivoDeRechazo>();
        if (area <= 0)
            motivos.Add(new MotivoDeRechazo(CamposDelBacheo.Area, MensajeAreaNoPositiva));
        if (area > AreaMaxima)
            motivos.Add(new MotivoDeRechazo(CamposDelBacheo.Area, MensajeAreaMaxima));
        return motivos;
    }

    /// <summary>Hasta dos decimales (0,01 m²), por el valor. La usa la forma del pedido (400, R-03).</summary>
    public static bool AreaTienePrecisionAdmitida(decimal area) => area % 0.01m == 0;

    /// <summary>
    /// Corrige el área, en <see cref="EstadoDeBacheo.Detectado"/> o en <see cref="EstadoDeBacheo.Reparado"/> (FR-008,
    /// FR-009). Sólo cambia el área. Devuelve los motivos; si hay alguno, no cambia nada.
    /// </summary>
    /// <exception cref="ArgumentException">El área tiene más de dos decimales (R-03).</exception>
    public IReadOnlyList<MotivoDeRechazo> CorregirArea(decimal area)
    {
        ExigirPrecisionDelArea(area);

        var motivos = ValidarArea(area);
        if (motivos.Count == 0)
            Area = area;
        return motivos;
    }

    /// <summary>
    /// Pasa de <see cref="EstadoDeBacheo.Detectado"/> a <see cref="EstadoDeBacheo.Reparado"/>. Si ya está reparado,
    /// devuelve el motivo y no cambia nada: no hay vuelta atrás ni segunda reparación (FR-010).
    /// </summary>
    public IReadOnlyList<MotivoDeRechazo> MarcarReparado()
    {
        if (Estado == EstadoDeBacheo.Reparado)
            return [new MotivoDeRechazo(CamposDelBacheo.Estado, MensajeYaReparado)];

        Estado = EstadoDeBacheo.Reparado;
        return [];
    }

    private static string MensajeFueraDelTramo(Tramo tramo) =>
        $"La progresiva debe estar dentro del tramo {tramo.Codigo}: entre " +
        $"{tramo.ProgresivaInicial.ToString("0.000", ComaDecimal)} y {tramo.ProgresivaFinal.ToString("0.000", ComaDecimal)} km.";

    // Una columna numeric(9,2) redondearía 3,755 en silencio: el invariante se protege aunque se saltee la forma (R-03).
    private static void ExigirPrecisionDelArea(decimal area)
    {
        if (!AreaTienePrecisionAdmitida(area))
            throw new ArgumentException($"El área admite hasta dos decimales; se recibió {area}.", nameof(area));
    }
}

/// <summary>El resultado de <see cref="Bacheo.Crear"/>: el bacheo creado o los motivos por los que no se pudo crear.</summary>
public sealed record CreacionDeBacheo(Bacheo? Bacheo, IReadOnlyList<MotivoDeRechazo> Motivos)
{
    public bool Creado => Bacheo is not null;
}
