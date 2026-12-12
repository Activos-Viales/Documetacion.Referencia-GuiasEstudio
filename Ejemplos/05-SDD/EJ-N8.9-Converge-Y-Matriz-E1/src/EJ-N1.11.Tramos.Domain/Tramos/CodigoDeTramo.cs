using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Tramos.Domain;

/// <summary>
/// Código de un tramo: 10 caracteres, los 6 primeros son el código de su ruta y los 4 últimos, dígitos de orden
/// (FR-002, FR-004). Se guarda normalizado: recortado y en mayúsculas.
/// </summary>
public sealed partial record CodigoDeTramo
{
    public const string MensajeDeFormato =
        "El código debe tener 10 caracteres: RN, RH o RI, seguido de ocho dígitos (por ejemplo, RN99990040).";

    public string Valor { get; }

    /// <summary>La ruta a la que pertenece el tramo: los 6 primeros caracteres del código.</summary>
    public CodigoDeRuta Ruta { get; }

    private CodigoDeTramo(string valor, CodigoDeRuta ruta)
    {
        Valor = valor;
        Ruta = ruta;
    }

    /// <summary>
    /// Normaliza (Trim + ToUpperInvariant, R-05) y valida el formato. Si no cumple, devuelve el motivo <c>codigo</c>
    /// con el formato esperado (CA-2.2). Que el código falte no es una regla de este objeto: lo frena la forma (400).
    /// </summary>
    public static bool TryCrear(
        string? valor,
        [NotNullWhen(true)] out CodigoDeTramo? codigo,
        [NotNullWhen(false)] out MotivoDeRechazo? motivo)
    {
        var normalizado = CodigoDeRuta.Normalizar(valor);
        if (Formato().IsMatch(normalizado) && CodigoDeRuta.TryCrear(normalizado[..6], out var ruta))
        {
            codigo = new CodigoDeTramo(normalizado, ruta);
            motivo = null;
            return true;
        }

        codigo = null;
        motivo = new MotivoDeRechazo(Campos.Codigo, MensajeDeFormato);
        return false;
    }

    // [0-9] y no \d: en .NET \d acepta dígitos de otras escrituras (R-05).
    [GeneratedRegex("^(RN|RH|RI)[0-9]{8}$")]
    private static partial Regex Formato();

    public override string ToString() => Valor;
}
