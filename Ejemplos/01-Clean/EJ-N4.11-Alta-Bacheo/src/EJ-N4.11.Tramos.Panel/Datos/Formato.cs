using System.Globalization;

namespace Tramos.Panel.Datos;

/// <summary>Los números como se leen en castellano: coma decimal (12,5 km).</summary>
public static class Formato
{
    private static readonly CultureInfo Castellano = CultureInfo.GetCultureInfo("es-AR");

    public static string Km(decimal valor) => valor.ToString("0.###", Castellano) + " km";

    public static string M2(decimal valor) => valor.ToString("0.00", Castellano) + " m²";
}
