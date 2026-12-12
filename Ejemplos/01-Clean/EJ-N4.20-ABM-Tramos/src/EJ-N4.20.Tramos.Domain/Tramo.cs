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

    /// <summary>
    /// La progresiva más grande que admite el diccionario de datos v1: precisión 9,3, es decir, hasta
    /// 999.999,999 km. La columna de la base tiene la misma precisión.
    /// </summary>
    public const decimal ProgresivaMaximaKm = 999_999.999m;

    /// <summary>Los decimales de una progresiva: tres, que en kilómetros son un metro (diccionario de datos v1).</summary>
    public const int DecimalesDeLaProgresiva = 3;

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
        Validar(superficie, progresivaOrigenKm, progresivaDestinoKm);

        return new Tramo
        {
            Id = Guid.NewGuid(),
            Codigo = codigo,
            Superficie = superficie,
            ProgresivaOrigenKm = progresivaOrigenKm,
            ProgresivaDestinoKm = progresivaDestinoKm,
        };
    }

    /// <summary>
    /// Corrige la superficie y las progresivas (historia HC-4). Las reglas son las mismas que al crear, y se
    /// revisan todas antes de cambiar nada: si una falla, el tramo queda como estaba. El código y la ruta no
    /// se corrigen aquí (Bloque 2).
    /// </summary>
    public void Modificar(Superficie superficie, decimal progresivaOrigenKm, decimal progresivaDestinoKm)
    {
        Validar(superficie, progresivaOrigenKm, progresivaDestinoKm);

        Superficie = superficie;
        ProgresivaOrigenKm = progresivaOrigenKm;
        ProgresivaDestinoKm = progresivaDestinoKm;
    }

    /// <summary>
    /// Las reglas del tramo. Cada rechazo nombra su dato (el segundo argumento), para que quien lo muestre
    /// lo ponga al lado de ese dato.
    /// </summary>
    private static void Validar(Superficie superficie, decimal progresivaOrigenKm, decimal progresivaDestinoKm)
    {
        if (!Enum.IsDefined(superficie))
            throw new DomainException(
                "La superficie del tramo es obligatoria: pavimentada o no pavimentada.", nameof(Superficie));

        if (progresivaOrigenKm < 0)
            throw new DomainException("La progresiva de origen no puede ser negativa.", nameof(ProgresivaOrigenKm));

        RevisarPrecision(progresivaOrigenKm, "de origen", nameof(ProgresivaOrigenKm));
        RevisarPrecision(progresivaDestinoKm, "de destino", nameof(ProgresivaDestinoKm));

        if (progresivaDestinoKm <= progresivaOrigenKm)
            throw new DomainException(
                "La progresiva de destino tiene que ser mayor que la de origen.", nameof(ProgresivaDestinoKm));
    }

    /// <summary>
    /// La precisión 9,3 del diccionario. Sin esta regla, la base guarda 12.3456 como 12.346 sin avisar,
    /// y rechaza 1000000 con un error que la API devuelve como 500.
    /// </summary>
    private static void RevisarPrecision(decimal progresivaKm, string cual, string dato)
    {
        if (progresivaKm > ProgresivaMaximaKm)
            throw new DomainException($"La progresiva {cual} no puede pasar de 999999.999 km.", dato);
        if (decimal.Round(progresivaKm, DecimalesDeLaProgresiva) != progresivaKm)
            throw new DomainException($"La progresiva {cual} admite hasta tres decimales: un metro.", dato);
    }
}
