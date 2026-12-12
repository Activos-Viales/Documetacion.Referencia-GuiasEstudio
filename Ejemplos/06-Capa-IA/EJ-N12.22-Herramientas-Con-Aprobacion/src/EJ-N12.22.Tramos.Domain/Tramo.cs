namespace Tramos.Domain;

/// <summary>
/// Versión reducida del tramo de la guía 1: sólo lo que necesita el bacheo (código y progresivas).
/// La entidad completa, con sus reglas, es la de EJ-N4.19.
/// </summary>
public class Tramo
{
    public string Codigo { get; }
    public decimal ProgresivaOrigenKm { get; }
    public decimal ProgresivaDestinoKm { get; }

    public Tramo(string codigo, decimal progresivaOrigenKm, decimal progresivaDestinoKm)
    {
        if (progresivaOrigenKm < 0)
            throw new DomainException("La progresiva de origen no puede ser negativa.");
        if (progresivaDestinoKm <= progresivaOrigenKm)
            throw new DomainException("La progresiva de destino tiene que ser mayor que la de origen.");
        Codigo = codigo;
        ProgresivaOrigenKm = progresivaOrigenKm;
        ProgresivaDestinoKm = progresivaDestinoKm;
    }
}
