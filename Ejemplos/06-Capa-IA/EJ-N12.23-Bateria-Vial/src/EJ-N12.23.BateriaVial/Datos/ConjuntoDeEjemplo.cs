using System.Globalization;

namespace BateriaVial.Datos;

public sealed record Zona(int Numero, string Nombre);

public sealed record Ruta(string Codigo, string Nombre, int Zona);

public sealed record Tramo(Guid Id, string Codigo, string Superficie, decimal Desde, decimal Hasta)
{
    /// <summary>Los 6 primeros caracteres del código son los de su ruta.</summary>
    public string Ruta => Codigo[..6];

    /// <summary>No se carga: se calcula.</summary>
    public decimal Longitud => Hasta - Desde;

    public bool Cubre(decimal km) => km >= Desde && km <= Hasta;
}

public sealed record Bacheo(Guid Id, string CodigoDeTramo, decimal Progresiva, decimal Area, string Estado);

/// <summary>
/// El conjunto de datos de ejemplo del caso de estudio (sección 3.1), en memoria. Los datos son ILUSTRATIVOS:
/// zonas, rutas, códigos, progresivas y áreas son inventados.
/// </summary>
public static class ConjuntoDeEjemplo
{
    public static readonly IReadOnlyList<Zona> Zonas =
    [
        new(1, "Zona Norte"),
        new(2, "Zona Sur"),
    ];

    public static readonly IReadOnlyList<Ruta> Rutas =
    [
        new("RN9999", "Ruta de ejemplo", 1),
        new("RN9998", "Ruta del puerto", 1),
        new("RH0001", "Ruta del sur", 2),
    ];

    public static readonly IReadOnlyList<Tramo> Tramos =
    [
        new(Guid.Parse("a1b2c3d4-0000-4000-8000-000000000020"), "RN99990020", "Pavimentada", 0m, 12.5m),
        new(Guid.Parse("a1b2c3d4-0000-4000-8000-000000000030"), "RN99990030", "NoPavimentada", 12.5m, 20m),
    ];

    public static readonly IReadOnlyList<Bacheo> Bacheos =
    [
        new(Guid.Parse("b1b2c3d4-0000-4000-8000-000000000001"), "RN99990020", 3.25m, 1.80m, "Detectado"),
    ];
}

/// <summary>Cómo se escriben los números en las respuestas: coma decimal, como los lee el inspector.</summary>
public static class Formato
{
    public static string Km(decimal km) => km.ToString("0.###", CultureInfo.InvariantCulture).Replace('.', ',');

    public static string Area(decimal m2) => m2.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

    public static string Superficie(string superficie) => superficie == "Pavimentada" ? "pavimentado" : "no pavimentado";
}
