namespace Tramos.Domain;

/// <summary>
/// El código de un tramo: la ruta (prefijo de dos letras y cuatro dígitos) y cuatro dígitos de
/// orden, diez caracteres en total. Por ejemplo, RN99990020 es el tramo 0020 de la ruta RN9999.
/// Es el formato del diccionario de datos v1 del caso de estudio.
/// Es un objeto de valor: no tiene identidad propia, y dos códigos con el mismo texto son iguales.
/// </summary>
public sealed record CodigoDeTramo
{
    private static readonly string[] Prefijos = ["RN", "RH", "RI"];

    /// <summary>El dato que nombran los rechazos del código: el del tramo.</summary>
    private const string Dato = nameof(Tramo.Codigo);

    public string Valor { get; }

    /// <summary>La ruta a la que pertenece el tramo: los seis primeros caracteres del código.</summary>
    public string Ruta => Valor[..6];

    // Constructor privado: un código sólo se obtiene con Crear, que comprueba el formato.
    private CodigoDeTramo(string valor) => Valor = valor;

    public static CodigoDeTramo Crear(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DomainException("El código de tramo es obligatorio.", Dato);

        var limpio = valor.Trim().ToUpperInvariant();
        var formatoValido = limpio.Length == 10
            && Prefijos.Contains(limpio[..2])
            && limpio[2..].All(char.IsAsciiDigit);

        if (!formatoValido)
            throw new DomainException(
                $"El código de tramo «{valor}» no tiene el formato esperado: RN, RH o RI, "
                + "cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).", Dato);

        return new CodigoDeTramo(limpio);
    }

    public override string ToString() => Valor;
}
