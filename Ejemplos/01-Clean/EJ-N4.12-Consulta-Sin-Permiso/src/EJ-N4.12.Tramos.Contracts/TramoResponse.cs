namespace Tramos.Contracts;

/// <summary>
/// Lo que la API publica de un tramo. Cada campo está porque lo pide la historia HC-3 del caso de estudio
/// («su identificador, su código, su superficie como palabra del catálogo y sus dos progresivas, y nada más»):
/// - Id: para pedir ese tramo otra vez (la ubicación que devuelve el alta lo usa);
/// - Codigo: el que la persona de carga lee en la lista; falta (null) si el tramo llegó incompleto desde QGIS;
/// - Superficie: la palabra del catálogo, no el número con que se guarda;
/// - ProgresivaOrigenKm y ProgresivaDestinoKm: dónde empieza y dónde termina el tramo en la ruta.
/// Lo que no está aquí no sale, aunque la entidad lo tenga.
/// </summary>
public record TramoResponse(
    Guid Id,
    string? Codigo,
    string Superficie,
    decimal ProgresivaOrigenKm,
    decimal ProgresivaDestinoKm);
