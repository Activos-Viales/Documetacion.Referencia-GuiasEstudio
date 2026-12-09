using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Tramos.Domain;

/// <summary>
/// Código de una ruta: RN, RH o RI seguido de cuatro dígitos, ya normalizado (recortado y en mayúsculas).
/// </summary>
public sealed partial record CodigoDeRuta
{
    public string Valor { get; }

    private CodigoDeRuta(string valor) => Valor = valor;

    /// <summary>
    /// Normaliza (Trim + ToUpperInvariant) y valida el formato. No lanza: devuelve false si no es un código de ruta.
    /// </summary>
    public static bool TryCrear(string? valor, [NotNullWhen(true)] out CodigoDeRuta? ruta)
    {
        var normalizado = Normalizar(valor);
        ruta = Formato().IsMatch(normalizado) ? new CodigoDeRuta(normalizado) : null;
        return ruta is not null;
    }

    internal static string Normalizar(string? valor) => (valor ?? string.Empty).Trim().ToUpperInvariant();

    // [0-9] y no \d: en .NET \d acepta dígitos de otras escrituras (R-05).
    [GeneratedRegex("^(RN|RH|RI)[0-9]{4}$")]
    private static partial Regex Formato();

    public override string ToString() => Valor;
}
