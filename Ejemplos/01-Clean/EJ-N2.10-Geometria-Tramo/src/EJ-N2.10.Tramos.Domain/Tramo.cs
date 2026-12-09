using NetTopologySuite.Geometries;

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

    /// <summary>
    /// La línea del tramo en el mapa. La dibuja el técnico desde QGIS, que escribe directo en la base: la
    /// aplicación la lee y no la escribe, por eso no hay ningún método que la cambie. Puede faltar: un tramo
    /// dado de alta desde la aplicación todavía no tiene línea. El diccionario de datos v1 no trae esta columna
    /// (la geometría entra con el Bloque 1): el nombre es ILUSTRATIVO.
    /// </summary>
    public LineString? Geometria { get; private set; }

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
        if (!Enum.IsDefined(superficie))
            throw new DomainException("La superficie del tramo es obligatoria: pavimentada o no pavimentada.");
        if (progresivaOrigenKm < 0)
            throw new DomainException("La progresiva de origen no puede ser negativa.");
        RevisarPrecision(progresivaOrigenKm, "de origen");
        RevisarPrecision(progresivaDestinoKm, "de destino");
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

    /// <summary>
    /// La precisión 9,3 del diccionario. Sin esta regla, la base guarda 12.3456 como 12.346 sin avisar,
    /// y rechaza 1000000 con un error que la API devuelve como 500.
    /// </summary>
    private static void RevisarPrecision(decimal progresivaKm, string cual)
    {
        if (progresivaKm > ProgresivaMaximaKm)
            throw new DomainException($"La progresiva {cual} no puede pasar de 999999.999 km.");
        if (decimal.Round(progresivaKm, DecimalesDeLaProgresiva) != progresivaKm)
            throw new DomainException($"La progresiva {cual} admite hasta tres decimales: un metro.");
    }
}
