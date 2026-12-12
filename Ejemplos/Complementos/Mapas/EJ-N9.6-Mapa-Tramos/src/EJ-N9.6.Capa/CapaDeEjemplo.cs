using NetTopologySuite.Geometries;

namespace Tramos.Capa;

/// <summary>
/// La capa publicada de EJ-N9.5, tal como la mostró su paso 4 (tres tramos vigentes; la baja no está), con las
/// líneas que le dibujó el técnico. Los dos bacheos son ILUSTRATIVOS: puntos inventados sobre dos de esos tramos.
/// </summary>
public static class CapaDeEjemplo
{
    private static readonly GeometryFactory Fabrica = new(new PrecisionModel(), CapaGeoJson.Srid);

    private static LineString Linea(params double[] lonLat) =>
        Fabrica.CreateLineString(lonLat.Chunk(2).Select(p => new Coordinate(p[0], p[1])).ToArray());

    public static IReadOnlyList<TramoPublicado> Tramos { get; } =
    [
        new(Guid.Parse("3f1c2a10-0000-4000-8000-000000000020"), "RN99990020", "pavimentada", false, 5094.5,
            Linea(-58.4, -34.6, -58.35, -34.62)),
        new(Guid.Parse("3f1c2a10-0000-4000-8000-000000000030"), "RN99990030", "no pavimentada", false, 5691.2,
            Linea(-58.35, -34.62, -58.32, -34.635, -58.3, -34.65)),
        new(Guid.Parse("3f1c2a10-0000-4000-8000-000000000050"), null, "no pavimentada", true, 3533.4,
            Linea(-58.3, -34.65, -58.27, -34.67)),
    ];

    public static IReadOnlyList<BacheoEnMapa> Bacheos { get; } =
    [
        new(Guid.Parse("b0000000-0000-4000-8000-000000000001"), "RN99990020", Fabrica.CreatePoint(new Coordinate(-58.39, -34.604))),
        new(Guid.Parse("b0000000-0000-4000-8000-000000000002"), "RN99990030", Fabrica.CreatePoint(new Coordinate(-58.32, -34.635))),
    ];
}
