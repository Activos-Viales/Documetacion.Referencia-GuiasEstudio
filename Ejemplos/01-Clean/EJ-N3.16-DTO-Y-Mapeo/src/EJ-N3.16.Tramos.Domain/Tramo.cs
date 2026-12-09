namespace Tramos.Domain;

/// <summary>
/// Un segmento de una ruta entre dos progresivas: la unidad central del caso.
/// Es una entidad: la identifica su Id, no sus datos.
/// </summary>
public class Tramo
{
    public Guid Id { get; private set; }

    /// <summary>
    /// Puede faltar. Un tramo cargado desde QGIS sin código existe igual y queda «incompleto»
    /// hasta que alguien lo completa: por eso el código no es un invariante del tramo.
    /// Que el alta desde la aplicación lo exija es una regla del caso de uso (EJ-N1.13).
    /// </summary>
    public CodigoDeTramo? Codigo { get; private set; }

    public Superficie Superficie { get; private set; }

    /// <summary>Progresiva de origen, en kilómetros desde el inicio de la ruta.</summary>
    public decimal ProgresivaOrigenKm { get; private set; }

    /// <summary>Progresiva de destino, en kilómetros desde el inicio de la ruta.</summary>
    public decimal ProgresivaDestinoKm { get; private set; }

    public decimal LongitudKm => ProgresivaDestinoKm - ProgresivaOrigenKm;

    public bool EstaIncompleto => Codigo is null;

    // Constructor privado: la única forma de crear un tramo es Crear, que hace cumplir las reglas.
    private Tramo() { }

    /// <summary>
    /// Crea un tramo. Las reglas de este método son las que, si se rompen, hacen que el tramo
    /// no deba existir en ninguna pantalla ni en ninguna vía de carga.
    /// </summary>
    public static Tramo Crear(
        CodigoDeTramo? codigo,
        Superficie superficie,
        decimal progresivaOrigenKm,
        decimal progresivaDestinoKm)
    {
        if (!Enum.IsDefined(superficie))
            throw new DomainException("La superficie del tramo es obligatoria: pavimentada o no pavimentada.");
        if (progresivaOrigenKm < 0)
            throw new DomainException("La progresiva de origen no puede ser negativa.");
        if (progresivaDestinoKm <= progresivaOrigenKm)
            throw new DomainException("La progresiva de destino tiene que ser mayor que la de origen.");

        return new Tramo
        {
            Id = Guid.NewGuid(),
            Codigo = codigo,
            Superficie = superficie,
            ProgresivaOrigenKm = progresivaOrigenKm,
            ProgresivaDestinoKm = progresivaDestinoKm,
        };
    }
}
