using Tramos.Contracts;

namespace Tramos.Panel.Datos;

/// <summary>
/// Datos ILUSTRATIVOS: los del conjunto de ejemplo del caso de estudio, escritos a mano.
/// El cascarón todavía no llama a la API. Los tramos ya tienen la forma que publica la API
/// (TramoResponse, de Contracts): cuando el panel la llame, esta lista se reemplaza por la respuesta.
/// </summary>
public static class DatosDeEjemplo
{
    public sealed record Zona(int Numero, string Nombre);

    public sealed record Ruta(string Codigo, string Nombre, int Zona);

    public sealed record Bacheo(string Tramo, decimal ProgresivaKm, decimal AreaM2, string Estado);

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

    public static readonly IReadOnlyList<TramoResponse> Tramos =
    [
        new(Guid.Parse("8f1c2a3e-0000-4000-8000-000000000020"), "RN99990020", "Pavimentada", 0m, 12.5m),
        new(Guid.Parse("8f1c2a3e-0000-4000-8000-000000000030"), "RN99990030", "NoPavimentada", 12.5m, 20m),
    ];

    public static readonly IReadOnlyList<Bacheo> Bacheos =
    [
        new("RN99990020", 3.25m, 1.80m, "Detectado"),
    ];

    /// <summary>Busca un tramo por su código, con la regla del diccionario: sin espacios y en mayúsculas.</summary>
    public static TramoResponse? TramoPorCodigo(string codigo) =>
        Tramos.FirstOrDefault(t => t.Codigo == codigo.Trim().ToUpperInvariant());
}
