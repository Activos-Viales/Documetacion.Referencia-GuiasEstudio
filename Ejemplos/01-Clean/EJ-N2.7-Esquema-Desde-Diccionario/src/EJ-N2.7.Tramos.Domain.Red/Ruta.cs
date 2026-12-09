namespace Tramos.Domain;

/// <summary>
/// Una ruta de la red: la identifica su código, el mismo que forma los seis primeros caracteres
/// del código de cada uno de sus tramos (RN9999 en RN99990020; ver CodigoDeTramo en EJ-N1.12).
/// Pertenece a una zona. Diccionario ILUSTRATIVO del ejemplo.
/// </summary>
public class Ruta
{
    public const int LargoDelCodigo = 6;
    public const int LargoMaximoDelNombre = 100;
    private static readonly string[] Prefijos = ["RN", "RH", "RI"];

    public string Codigo { get; private set; } = "";

    public string Nombre { get; private set; } = "";

    /// <summary>La zona a la que pertenece. Es el dato del diccionario «ruta → zona».</summary>
    public int ZonaId { get; private set; }

    private Ruta() { }

    public static Ruta Crear(string? codigo, string? nombre, int zonaId)
    {
        var limpio = codigo?.Trim().ToUpperInvariant() ?? "";
        var formatoValido = limpio.Length == LargoDelCodigo
            && Prefijos.Contains(limpio[..2])
            && limpio[2..].All(char.IsAsciiDigit);
        if (!formatoValido)
            throw new DomainException(
                $"El código de ruta «{codigo}» no tiene el formato esperado: RN, RH o RI y cuatro dígitos (por ejemplo, RN9999).");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre de la ruta es obligatorio.");
        if (nombre.Trim().Length > LargoMaximoDelNombre)
            throw new DomainException($"El nombre de la ruta no puede pasar de {LargoMaximoDelNombre} caracteres.");
        if (zonaId <= 0)
            throw new DomainException("La ruta tiene que pertenecer a una zona.");

        return new Ruta { Codigo = limpio, Nombre = nombre.Trim(), ZonaId = zonaId };
    }

    /// <summary>
    /// Cambia el nombre de la ruta, con la misma regla del alta. El código no cambia: es la clave.
    /// (Segunda parte: lo usa el programa para mostrar qué pasa con un cambio hecho sobre lo leído.)
    /// </summary>
    public void CambiarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre de la ruta es obligatorio.");
        if (nombre.Trim().Length > LargoMaximoDelNombre)
            throw new DomainException($"El nombre de la ruta no puede pasar de {LargoMaximoDelNombre} caracteres.");

        Nombre = nombre.Trim();
    }
}
