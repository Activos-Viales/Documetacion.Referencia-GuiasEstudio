namespace Contraste.Domain;

/// <summary>
/// Un bacheo en un punto de un tramo (diccionario de datos v1, fila «Bacheo»): progresiva dentro del tramo,
/// área mayor que cero, y nace detectado. El mismo de la cadena, sin la navegación al tramo.
/// </summary>
public class Bacheo
{
    public Guid Id { get; private set; }
    public Guid TramoId { get; private set; }
    public decimal ProgresivaKm { get; private set; }
    public decimal AreaM2 { get; private set; }
    public EstadoDeBacheo Estado { get; private set; }

    private Bacheo() { }

    public static Bacheo Crear(Tramo tramo, decimal progresivaKm, decimal areaM2)
    {
        if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)
            throw new DomainException(
                $"El bacheo tiene que estar dentro del tramo: entre {tramo.ProgresivaOrigenKm} y {tramo.ProgresivaDestinoKm} km.");
        if (areaM2 <= 0)
            throw new DomainException("El área del bacheo tiene que ser mayor que cero.");
        return new Bacheo
        {
            Id = Guid.NewGuid(),
            TramoId = tramo.Id,
            ProgresivaKm = progresivaKm,
            AreaM2 = areaM2,
            Estado = EstadoDeBacheo.Detectado,
        };
    }
}

public enum EstadoDeBacheo
{
    Detectado = 1,
    Reparado = 2,
}

public class DomainException(string mensaje) : Exception(mensaje);
