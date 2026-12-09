namespace Tramos.Contracts.Cuentas;

/// <summary>
/// Los niveles de usuario del organismo, como roles: cada cuenta tiene uno. Los niveles son acumulativos (el 2 puede
/// todo lo del 1), y eso no se resuelve dándole dos roles a una cuenta sino en las políticas: cada política dice qué
/// roles la cumplen (ver <see cref="Politicas"/>). Van en Contracts porque el panel también los lee de la cookie.
/// </summary>
public static class Niveles
{
    /// <summary>Nivel 1 · Consulta: «Solo lectura».</summary>
    public const string Consulta = "Consulta";

    /// <summary>Nivel 2 · Carga de datos: «Alta y modificación».</summary>
    public const string Carga = "Carga";

    /// <summary>
    /// Nivel 4 · Administrador: lo crea el primer arranque. Como los niveles son acumulativos, puede lo mismo que el 2.
    /// El nivel 3 (analista de priorización) está previsto sin funciones propias: no tiene rol en este paso.
    /// </summary>
    public const string Administrador = "Administrador";

    /// <summary>Todos los roles que la aplicación crea si faltan.</summary>
    public static readonly string[] Todos = [Consulta, Carga, Administrador];
}

/// <summary>
/// Las políticas de autorización: una por columna de la matriz nivel × operación del caso. El nombre dice qué
/// permite, no a quién: así una operación pide «Lectura» y no tiene que saber qué niveles leen.
/// </summary>
public static class Politicas
{
    /// <summary>Leer: la cumplen los niveles 1, 2 y 4.</summary>
    public const string Lectura = "Lectura";

    /// <summary>Dar de alta y modificar: la cumplen los niveles 2 y 4. El nivel 1 recibe 403.</summary>
    public const string AltaYModificacion = "AltaYModificacion";

    /// <summary>
    /// Por recurso (ILUSTRATIVO: el caso de estudio no tiene esta regla): la ruta del tramo es de la zona de la cuenta.
    /// No se aplica con [Authorize]: hace falta el recurso, y el recurso se lee en la acción.
    /// </summary>
    public const string MismaZona = "MismaZona";

    /// <summary>Los roles que cumplen «Lectura».</summary>
    public static readonly string[] QuienesLeen = [Niveles.Consulta, Niveles.Carga, Niveles.Administrador];

    /// <summary>Los roles que cumplen «AltaYModificacion».</summary>
    public static readonly string[] QuienesCargan = [Niveles.Carga, Niveles.Administrador];
}

/// <summary>Los datos de la cuenta que viajan en la cookie, además del nombre y el rol.</summary>
public static class Reclamos
{
    /// <summary>La zona en la que carga una cuenta de nivel 2 (ILUSTRATIVO). Una cuenta sin zona no da de alta.</summary>
    public const string Zona = "zona";
}
