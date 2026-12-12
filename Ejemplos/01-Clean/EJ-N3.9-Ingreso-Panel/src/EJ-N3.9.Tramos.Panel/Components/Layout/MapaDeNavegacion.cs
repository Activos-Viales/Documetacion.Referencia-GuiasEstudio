namespace Tramos.Panel.Components.Layout;

/// <summary>
/// El mapa de navegación del panel: un solo lugar para las secciones y sus rótulos.
/// Lo leen el menú lateral, el menú horizontal y la página de inicio, así que una sección nueva
/// se agrega aquí y aparece en los tres.
/// </summary>
public static class MapaDeNavegacion
{
    public sealed record Seccion(string Titulo, string Ruta, string Descripcion);

    public sealed record Grupo(string Id, string Titulo, IReadOnlyList<Seccion> Secciones);

    public static readonly IReadOnlyList<Grupo> Grupos =
    [
        new("red-vial", "Red vial",
        [
            new("Zonas", "zonas", "Las zonas en que el organismo divide la red."),
            new("Rutas", "rutas", "Cada ruta, con su código y su zona."),
            new("Tramos", "tramos", "Las partes de cada ruta, entre dos progresivas."),
        ]),
        new("activos", "Activos",
        [
            new("Bacheos", "bacheos", "Los baches detectados y reparados en cada tramo."),
        ]),
    ];

    /// <summary>
    /// El grupo de la sección en la que está la persona, según la ruta relativa (por ejemplo «tramos/12»),
    /// o null si no está en ninguna (la página de inicio).
    /// </summary>
    public static string? GrupoDe(string rutaRelativa)
    {
        var primerSegmento = rutaRelativa.Split('/', '?', '#')[0];
        return Grupos.FirstOrDefault(g => g.Secciones.Any(s => string.Equals(s.Ruta, primerSegmento, StringComparison.OrdinalIgnoreCase)))?.Id;
    }
}
