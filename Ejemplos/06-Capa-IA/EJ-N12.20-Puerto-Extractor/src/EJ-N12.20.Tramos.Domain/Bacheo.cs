namespace Tramos.Domain;

/// <summary>
/// Un bacheo en un punto de un tramo. Las reglas son las del diccionario del caso: la progresiva dentro
/// del tramo, el área mayor que cero, y nace detectado. No saben de dónde vienen los datos: de un
/// formulario o de un modelo, se aplican igual.
/// </summary>
public class Bacheo
{
    public Guid Id { get; private set; }
    public string CodigoDeTramo { get; private set; } = "";
    public decimal ProgresivaKm { get; private set; }
    public decimal AreaM2 { get; private set; }
    public EstadoDeBacheo Estado { get; private set; }

    private Bacheo() { }

    public static Bacheo Crear(Tramo tramo, decimal progresivaKm, decimal areaM2)
    {
        ArgumentNullException.ThrowIfNull(tramo);
        if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)
            throw new DomainException(
                $"El bacheo tiene que estar dentro del tramo: entre {tramo.ProgresivaOrigenKm} y {tramo.ProgresivaDestinoKm} km.");
        if (areaM2 <= 0)
            throw new DomainException("El área del bacheo tiene que ser mayor que cero.");

        return new Bacheo
        {
            Id = Guid.NewGuid(),
            CodigoDeTramo = tramo.Codigo,
            ProgresivaKm = progresivaKm,
            AreaM2 = areaM2,
            Estado = EstadoDeBacheo.Detectado,
        };
    }
}
