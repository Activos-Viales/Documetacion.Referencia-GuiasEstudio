namespace Tramos.Domain;

/// <summary>
/// Un bacheo en un punto de un tramo. Las reglas son las del diccionario del caso: la progresiva dentro
/// del tramo, el área mayor que cero, y nace detectado. Respecto de EJ-N12.20 suma la fecha y el autor del
/// alta: toda escritura los lleva, y los pone quien llama al dominio, no el texto del pedido.
/// </summary>
public class Bacheo
{
    public Guid Id { get; private set; }
    public string CodigoDeTramo { get; private set; } = "";
    public decimal ProgresivaKm { get; private set; }
    public decimal AreaM2 { get; private set; }
    public EstadoDeBacheo Estado { get; private set; }
    public DateTimeOffset FechaAlta { get; private set; }
    public string AutorAlta { get; private set; } = "";

    private Bacheo() { }

    public static Bacheo Crear(Tramo tramo, decimal progresivaKm, decimal areaM2, string autorAlta, DateTimeOffset fechaAlta)
    {
        ArgumentNullException.ThrowIfNull(tramo);
        if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)
            throw new DomainException(
                $"El bacheo tiene que estar dentro del tramo: entre {tramo.ProgresivaOrigenKm} y {tramo.ProgresivaDestinoKm} km.");
        if (areaM2 <= 0)
            throw new DomainException("El área del bacheo tiene que ser mayor que cero.");
        if (string.IsNullOrWhiteSpace(autorAlta))
            throw new DomainException("Todo bacheo lleva el autor del alta.");

        return new Bacheo
        {
            Id = Guid.NewGuid(),
            CodigoDeTramo = tramo.Codigo,
            ProgresivaKm = progresivaKm,
            AreaM2 = areaM2,
            Estado = EstadoDeBacheo.Detectado,
            FechaAlta = fechaAlta,
            AutorAlta = autorAlta,
        };
    }

    /// <summary>Un bacheo que ya estaba guardado (lo usa el repositorio para los datos de ejemplo).</summary>
    public static Bacheo Existente(Guid id, string codigoDeTramo, decimal progresivaKm, decimal areaM2,
        EstadoDeBacheo estado, DateTimeOffset fechaAlta, string autorAlta) => new()
    {
        Id = id,
        CodigoDeTramo = codigoDeTramo,
        ProgresivaKm = progresivaKm,
        AreaM2 = areaM2,
        Estado = estado,
        FechaAlta = fechaAlta,
        AutorAlta = autorAlta,
    };
}
