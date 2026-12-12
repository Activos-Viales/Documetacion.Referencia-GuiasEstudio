namespace Tramos.Contracts.Cuentas;

/// <summary>
/// Lo que el panel y la API tienen que acordar para que la cookie que emite una la lea la otra. Además de estos dos
/// valores, las dos usan el mismo esquema (Identity.Application) y el mismo anillo de claves (un directorio que se
/// configura con Sesion__DirectorioDeClaves, fuera del repositorio).
/// </summary>
public static class Sesion
{
    /// <summary>El nombre de la cookie de sesión.</summary>
    public const string Cookie = ".Tramos.Sesion";

    /// <summary>El nombre de aplicación de Data Protection: con otro, las claves no se comparten.</summary>
    public const string Aplicacion = "Tramos";
}
