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
    /// Baja lógica: el tramo se retira sin borrarlo. Deja de aparecer en las consultas de la aplicación, pero la fila
    /// queda en la base y se sabe que existió. Es una decisión del negocio, y por eso vive aquí; cómo se filtran los
    /// dados de baja al consultar es de Infrastructure.
    /// </summary>
    public bool DadoDeBaja { get; private set; }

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
        RevisarSuperficieYProgresivas(superficie, progresivaOrigenKm, progresivaDestinoKm);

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
    /// Corrige la superficie y las progresivas (historia HC-4), con las mismas reglas que el alta. No guarda los
    /// valores anteriores: quién corrigió y cuándo lo anota la persistencia, no el tramo.
    /// </summary>
    public void Corregir(Superficie superficie, decimal progresivaOrigenKm, decimal progresivaDestinoKm)
    {
        if (DadoDeBaja)
            throw new DomainException("Un tramo dado de baja no se corrige.");
        RevisarSuperficieYProgresivas(superficie, progresivaOrigenKm, progresivaDestinoKm);

        Superficie = superficie;
        ProgresivaOrigenKm = progresivaOrigenKm;
        ProgresivaDestinoKm = progresivaDestinoKm;
    }

    /// <summary>Retira el tramo sin borrarlo. Uno dado de baja no se da de baja otra vez.</summary>
    public void DarDeBaja()
    {
        if (DadoDeBaja)
            throw new DomainException("El tramo ya está dado de baja.");
        DadoDeBaja = true;
    }

    private static void RevisarSuperficieYProgresivas(
        Superficie superficie, decimal progresivaOrigenKm, decimal progresivaDestinoKm)
    {
        if (!Enum.IsDefined(superficie))
            throw new DomainException("La superficie del tramo es obligatoria: pavimentada o no pavimentada.");
        if (progresivaOrigenKm < 0)
            throw new DomainException("La progresiva de origen no puede ser negativa.");
        RevisarPrecision(progresivaOrigenKm, "de origen");
        RevisarPrecision(progresivaDestinoKm, "de destino");
        if (progresivaDestinoKm <= progresivaOrigenKm)
            throw new DomainException("La progresiva de destino tiene que ser mayor que la de origen.");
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
