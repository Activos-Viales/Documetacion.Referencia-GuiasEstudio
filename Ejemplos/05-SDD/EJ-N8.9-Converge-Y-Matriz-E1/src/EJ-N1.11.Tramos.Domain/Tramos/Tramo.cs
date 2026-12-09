namespace Tramos.Domain;

/// <summary>
/// Porción de una ruta delimitada por dos progresivas, en kilómetros. La fecha y el autor del alta no son parte del
/// Domain: los asigna la persistencia (R-10).
/// </summary>
public sealed class Tramo
{
    public const decimal ProgresivaMaxima = 999999.999m;

    public const string MensajeNegativa = "Las progresivas no pueden ser negativas.";
    public const string MensajeFinalNoMayor = "La progresiva final debe ser mayor que la inicial.";
    public const string MensajePrecision = "Las progresivas admiten hasta tres decimales (precisión de un metro).";
    public const string MensajeMaximo = "Las progresivas no pueden superar 999999,999 km.";

    public Guid Id { get; private set; }
    public CodigoDeTramo Codigo { get; private set; } = null!;
    public CodigoDeRuta Ruta { get; private set; } = null!;
    public Superficie Superficie { get; private set; }
    public decimal ProgresivaInicial { get; private set; }
    public decimal ProgresivaFinal { get; private set; }

    // Para EF Core: rehidrata desde la base sin volver a validar.
    private Tramo()
    {
    }

    /// <summary>
    /// Crea un tramo o devuelve todos los motivos que incumple, nunca sólo el primero (CA-2.7). No lanza por reglas.
    /// </summary>
    public static CreacionDeTramo Crear(string codigo, Superficie superficie, decimal progresivaInicial, decimal progresivaFinal)
    {
        var motivos = new List<MotivoDeRechazo>();

        CodigoDeTramo.TryCrear(codigo, out var codigoDeTramo, out var motivoDeCodigo);
        if (motivoDeCodigo is not null)
            motivos.Add(motivoDeCodigo);

        ValidarProgresiva(Campos.ProgresivaInicial, progresivaInicial, motivos);
        ValidarProgresiva(Campos.ProgresivaFinal, progresivaFinal, motivos);
        if (progresivaFinal <= progresivaInicial)
            motivos.Add(new MotivoDeRechazo(Campos.ProgresivaFinal, MensajeFinalNoMayor));

        if (motivos.Count > 0)
            return new CreacionDeTramo(null, motivos);

        return new CreacionDeTramo(new Tramo
        {
            Id = Guid.CreateVersion7(),
            Codigo = codigoDeTramo!,
            Ruta = codigoDeTramo!.Ruta,
            Superficie = superficie,
            ProgresivaInicial = progresivaInicial,
            ProgresivaFinal = progresivaFinal,
        }, []);
    }

    private static void ValidarProgresiva(string campo, decimal valor, List<MotivoDeRechazo> motivos)
    {
        if (valor < 0)
            motivos.Add(new MotivoDeRechazo(campo, MensajeNegativa));
        if (valor > ProgresivaMaxima)
            motivos.Add(new MotivoDeRechazo(campo, MensajeMaximo));
        // Por el valor y no por decimal.Scale: 12.3500 tiene escala 4 pero tres decimales significativos (R-06).
        if (valor % 0.001m != 0)
            motivos.Add(new MotivoDeRechazo(campo, MensajePrecision));
    }
}

/// <summary>El resultado de <see cref="Tramo.Crear"/>: el tramo creado o los motivos por los que no se pudo crear.</summary>
public sealed record CreacionDeTramo(Tramo? Tramo, IReadOnlyList<MotivoDeRechazo> Motivos)
{
    public bool Creado => Tramo is not null;
}
