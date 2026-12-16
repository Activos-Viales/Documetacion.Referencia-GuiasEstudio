namespace Contraste.Infrastructure.Ef;

/// <summary>
/// Una fila de la función bacheos_de_tramo(uuid). No es del dominio: es la forma de lo que devuelve la base.
/// Sin clave: EF la materializa y no la sigue; no se agrega, no se modifica, no se guarda.
/// </summary>
public class BacheoDeTramo
{
    public decimal ProgresivaKm { get; private set; }
    public decimal AreaM2 { get; private set; }
    public int Estado { get; private set; }
}
