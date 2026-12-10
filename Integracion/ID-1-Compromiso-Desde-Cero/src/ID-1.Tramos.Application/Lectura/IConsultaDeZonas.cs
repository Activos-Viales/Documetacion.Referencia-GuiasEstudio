namespace Tramos.Application.Lectura;

/// <summary>Una zona, como se muestra (propio de ID-1, I5, HC-1).</summary>
public sealed record ZonaDto(int Numero, string Nombre);

/// <summary>Una ruta, como se muestra, con el número de su zona (propio de ID-1, I5, HC-1).</summary>
public sealed record RutaDto(string Codigo, string Nombre, int Zona);

/// <summary>
/// Propio de ID-1 (I5, HC-1): la consulta de zonas y rutas, de sólo lectura. En esta versión zonas y rutas no se
/// crean, ni se cambian, ni se borran por la aplicación (matriz del caso): las trae la semilla. El dominio ya tiene
/// Zona y Ruta (EJ-N4.20); lo que faltaba era leerlas desde la API. Null si la zona o la ruta no existe.
/// </summary>
public interface IConsultaDeZonas
{
    Task<IReadOnlyList<ZonaDto>> ZonasAsync(CancellationToken ct = default);
    Task<ZonaDto?> ZonaAsync(int numero, CancellationToken ct = default);
    /// <summary>Las rutas de esa zona, ordenadas por código; null si la zona no existe.</summary>
    Task<IReadOnlyList<RutaDto>?> RutasDeLaZonaAsync(int numero, CancellationToken ct = default);
    Task<IReadOnlyList<RutaDto>> RutasAsync(CancellationToken ct = default);
    Task<RutaDto?> RutaAsync(string codigo, CancellationToken ct = default);
}
