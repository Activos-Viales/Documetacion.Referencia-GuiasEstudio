namespace Tramos.Infrastructure.Persistence.Trazabilidad;

/// <summary>
/// Las cuatro columnas de la trazabilidad del tramo: fecha y autor del alta y de la última modificación. Son
/// propiedades «en la sombra»: existen en el modelo y en la tabla, pero no en la clase Tramo, que no se entera.
/// No se guardan los valores anteriores: es la última modificación, no un historial.
/// </summary>
public static class ColumnasDeTrazabilidad
{
    public const string FechaDeAlta = "FechaDeAlta";
    public const string AutorDelAlta = "AutorDelAlta";
    public const string FechaDeModificacion = "FechaDeModificacion";
    public const string AutorDeLaModificacion = "AutorDeLaModificacion";

    /// <summary>El largo del nombre de cuenta que se guarda como autor.</summary>
    public const int LargoDelAutor = 100;

    /// <summary>
    /// El rol de la base al que pertenece la cuenta de la aplicación. La base confía en el autor que manda una cuenta
    /// de este rol (lo toma de la identidad); a cualquier otra cuenta, como la de quien edita desde QGIS, la firma con
    /// su propio nombre. Lo crea la migración Trazabilidad.
    /// </summary>
    public const string RolDeLaAplicacion = "tramos_aplicacion";
}
