using System.IO.Compression;
using System.Text;

namespace LeerKmz.Tests;

public class LectorKmzTests
{
    private static string RutaKmzDeEJ_N9_3 =>
        Path.Combine(TestContext.CurrentContext.TestDirectory, "datos", "red-sintetica.kmz");

    /// <summary>Un KMZ en memoria: un ZIP con el KML dado, llamado como se pida.</summary>
    private static MemoryStream Kmz(string kml, string nombre = "doc.kml")
    {
        var memoria = new MemoryStream();
        using (var zip = new ZipArchive(memoria, ZipArchiveMode.Create, leaveOpen: true))
        using (var escritor = new StreamWriter(zip.CreateEntry(nombre).Open(), Encoding.UTF8))
            escritor.Write(kml);
        memoria.Position = 0;
        return memoria;
    }

    private static string Kml(string marcas) =>
        $"""<kml xmlns="http://www.opengis.net/kml/2.2"><Document>{marcas}</Document></kml>""";

    [Test]
    public void Lee_la_linea_del_KMZ_de_EJ_N9_3_y_deja_el_punto()
    {
        using var archivo = File.OpenRead(RutaKmzDeEJ_N9_3);
        var lineas = LectorKmz.LeerLineas(archivo);

        Assert.That(lineas, Has.Count.EqualTo(1));
        Assert.That(lineas[0].Nombre, Is.EqualTo("RN99990030"));
        Assert.That(lineas[0].Linea.NumPoints, Is.EqualTo(3));
        Assert.That(lineas[0].Linea.SRID, Is.EqualTo(4326));
        Assert.That(lineas[0].Linea.Coordinates[0].X, Is.EqualTo(-58.35), "la longitud va primero en KML");
        Assert.That(lineas[0].Linea.Coordinates[0].Y, Is.EqualTo(-34.62));
    }

    [Test]
    public void La_altura_del_KMZ_se_anota_y_se_descarta()
    {
        using var archivo = File.OpenRead(RutaKmzDeEJ_N9_3);
        var linea = LectorKmz.LeerLineas(archivo)[0];

        Assert.That(linea.TraiaAltura, Is.True);
        Assert.That(double.IsNaN(linea.Linea.Coordinates[0].Z), Is.True, "la línea guardable no tiene altura");
    }

    [Test]
    public void Un_KMZ_sin_KML_adentro_se_rechaza()
    {
        using var kmz = Kmz("no es KML", nombre: "leeme.txt");
        var e = Assert.Throws<FormatException>(() => LectorKmz.LeerLineas(kmz));
        Assert.That(e!.Message, Does.Contain("no trae ningún archivo .kml"));
    }

    [Test]
    public void Una_linea_de_un_solo_punto_se_rechaza()
    {
        using var kmz = Kmz(Kml("<Placemark><name>X</name><LineString><coordinates>-58.4,-34.6</coordinates></LineString></Placemark>"));
        var e = Assert.Throws<FormatException>(() => LectorKmz.LeerLineas(kmz));
        Assert.That(e!.Message, Does.Contain("dos puntos o más"));
    }

    [Test]
    public void Una_coordenada_fuera_de_los_grados_se_rechaza()
    {
        using var kmz = Kmz(Kml("<Placemark><name>X</name><LineString><coordinates>5800000,6150000 5800100,6150100</coordinates></LineString></Placemark>"));
        var e = Assert.Throws<FormatException>(() => LectorKmz.LeerLineas(kmz));
        Assert.That(e!.Message, Does.Contain("fuera de los grados de WGS 84"));
    }

    [Test]
    public void Un_KMZ_sin_lineas_no_devuelve_ninguna()
    {
        using var kmz = Kmz(Kml("<Placemark><name>P</name><Point><coordinates>-58.33,-34.635,14</coordinates></Point></Placemark>"));
        Assert.That(LectorKmz.LeerLineas(kmz), Is.Empty);
    }
}
