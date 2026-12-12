namespace Tramos.Domain;

/// <summary>
/// Un bacheo (un daño del pavimento registrado en el inventario) en un punto de un tramo.
/// Es el primero de los elementos que «cuelgan del tramo». Diccionario de datos v1 del caso, fila «Bacheo»:
/// progresiva dentro del tramo y con precisión 9,3; área mayor que cero y con precisión 7,2; y nace detectado.
/// </summary>
public class Bacheo
{
    public Guid Id { get; private set; }

    /// <summary>El tramo al que pertenece: el dato que guarda la base (clave foránea).</summary>
    public Guid TramoId { get; private set; }

    /// <summary>
    /// El mismo tramo, como objeto (navegación). Puede estar en null aunque TramoId tenga valor:
    /// EF Core no lo trae si la consulta no lo pide.
    /// </summary>
    public Tramo? Tramo { get; private set; }

    /// <summary>Dónde está, en kilómetros desde el inicio de la ruta.</summary>
    public decimal ProgresivaKm { get; private set; }

    /// <summary>Superficie del daño, en metros cuadrados.</summary>
    public decimal AreaM2 { get; private set; }

    public EstadoDeBacheo Estado { get; private set; }

    /// <summary>El área más grande que admite el diccionario de datos v1: precisión 7,2, hasta 99.999,99 m².</summary>
    public const decimal AreaMaximaM2 = 99_999.99m;

    /// <summary>Los decimales del área: dos (diccionario de datos v1).</summary>
    public const int DecimalesDelArea = 2;

    // Constructor privado: un bacheo se crea con Crear, que hace cumplir las reglas.
    private Bacheo() { }

    /// <summary>
    /// Crea un bacheo sobre un tramo. Estas reglas valen para toda vía de carga: el panel, la API o una prueba.
    /// Cada rechazo nombra su dato, para que quien lo muestre lo ponga al lado de ese dato.
    /// </summary>
    public static Bacheo Crear(Tramo tramo, decimal progresivaKm, decimal areaM2)
    {
        ArgumentNullException.ThrowIfNull(tramo);

        // La misma precisión que la progresiva del tramo: hasta 999999.999 km, con tres decimales.
        if (progresivaKm > Tramo.ProgresivaMaximaKm)
            throw new DomainException("La progresiva del bacheo no puede pasar de 999999.999 km.", nameof(ProgresivaKm));
        if (decimal.Round(progresivaKm, Tramo.DecimalesDeLaProgresiva) != progresivaKm)
            throw new DomainException("La progresiva del bacheo admite hasta tres decimales: un metro.", nameof(ProgresivaKm));

        if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)
            throw new DomainException(
                $"El bacheo tiene que estar dentro del tramo: entre {tramo.ProgresivaOrigenKm} y {tramo.ProgresivaDestinoKm} km.",
                nameof(ProgresivaKm));

        ValidarArea(areaM2);

        return new Bacheo
        {
            Id = Guid.NewGuid(),
            TramoId = tramo.Id,
            Tramo = tramo,
            ProgresivaKm = progresivaKm,
            AreaM2 = areaM2,
            Estado = EstadoDeBacheo.Detectado,
        };
    }

    public void CorregirArea(decimal areaM2)
    {
        ValidarArea(areaM2);
        AreaM2 = areaM2;
    }

    public void MarcarReparado()
    {
        if (Estado == EstadoDeBacheo.Reparado)
            throw new DomainException("El bacheo ya está reparado.", nameof(Estado));
        Estado = EstadoDeBacheo.Reparado;
    }

    /// <summary>
    /// El área: mayor que cero y con la precisión 7,2 del diccionario. Sin las dos últimas reglas, la base
    /// guarda 1.234 como 1.23 sin avisar y rechaza 100000 con un error que la API devolvería como 500.
    /// </summary>
    private static void ValidarArea(decimal areaM2)
    {
        if (areaM2 <= 0)
            throw new DomainException("El área del bacheo tiene que ser mayor que cero.", nameof(AreaM2));
        if (areaM2 > AreaMaximaM2)
            throw new DomainException("El área del bacheo no puede pasar de 99999.99 m².", nameof(AreaM2));
        if (decimal.Round(areaM2, DecimalesDelArea) != areaM2)
            throw new DomainException("El área del bacheo admite hasta dos decimales.", nameof(AreaM2));
    }
}
