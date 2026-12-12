using System.Globalization;
using System.IO.Compression;
using System.Xml.Linq;
using NetTopologySuite.Geometries;

namespace LeerKmz;

/// <summary>Una línea leída del KMZ: su nombre, la línea en 4326 (sin altura) y si el archivo traía altura.</summary>
public sealed record LineaLeida(string Nombre, LineString Linea, bool TraiaAltura);

/// <summary>
/// Lee las líneas de un KMZ. Un KMZ es un ZIP con un KML adentro; el KML es XML con coordenadas
/// «longitud,latitud[,altura]» en WGS 84 (grados). Aquí se toman sólo las líneas (LineString):
/// los puntos y los demás elementos se ignoran.
/// </summary>
public static class LectorKmz
{
    private static readonly XNamespace Kml = "http://www.opengis.net/kml/2.2";
    private static readonly GeometryFactory Fabrica = new(new PrecisionModel(), 4326);

    public static IReadOnlyList<LineaLeida> LeerLineas(Stream kmz)
    {
        using var zip = new ZipArchive(kmz, ZipArchiveMode.Read, leaveOpen: true);
        var entrada = zip.Entries.FirstOrDefault(e => e.FullName.EndsWith(".kml", StringComparison.OrdinalIgnoreCase))
            ?? throw new FormatException("el KMZ no trae ningún archivo .kml");

        XDocument kml;
        using (var contenido = entrada.Open())
            kml = XDocument.Load(contenido);

        var lineas = new List<LineaLeida>();
        foreach (var marca in kml.Descendants(Kml + "Placemark"))
        {
            var linea = marca.Descendants(Kml + "LineString").FirstOrDefault();
            if (linea is null)
                continue;

            var nombre = ((string?)marca.Element(Kml + "name"))?.Trim() ?? "(sin nombre)";
            var texto = (string?)linea.Element(Kml + "coordinates")
                ?? throw new FormatException($"«{nombre}»: la línea no trae coordenadas");
            var (puntos, traiaAltura) = Coordenadas(texto, nombre);
            if (puntos.Length < 2)
                throw new FormatException($"«{nombre}»: una línea necesita dos puntos o más, y trae {puntos.Length}");

            lineas.Add(new LineaLeida(nombre, Fabrica.CreateLineString(puntos), traiaAltura));
        }
        return lineas;
    }

    private static (Coordinate[] Puntos, bool TraiaAltura) Coordenadas(string texto, string nombre)
    {
        var puntos = new List<Coordinate>();
        var traiaAltura = false;
        foreach (var tupla in texto.Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries))
        {
            var partes = tupla.Split(',');
            if (partes.Length is < 2 or > 3
                || !double.TryParse(partes[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var lon)
                || !double.TryParse(partes[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var lat))
                throw new FormatException($"«{nombre}»: «{tupla}» no es «longitud,latitud[,altura]»");
            if (lon is < -180 or > 180 || lat is < -90 or > 90)
                throw new FormatException($"«{nombre}»: «{tupla}» está fuera de los grados de WGS 84");

            traiaAltura |= partes.Length == 3;   // la altura se descarta: la columna del tramo es 2D
            puntos.Add(new Coordinate(lon, lat));
        }
        return (puntos.ToArray(), traiaAltura);
    }
}
