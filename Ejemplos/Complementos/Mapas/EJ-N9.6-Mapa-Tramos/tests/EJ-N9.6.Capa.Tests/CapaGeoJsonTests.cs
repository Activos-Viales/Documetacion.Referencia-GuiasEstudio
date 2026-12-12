using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using NetTopologySuite.Geometries;
using NUnit.Framework;

namespace Tramos.Capa.Tests;

public class CapaGeoJsonTests
{
    private static JsonNode Capa() =>
        JsonNode.Parse(CapaGeoJson.Serializar(CapaDeEjemplo.Tramos, CapaDeEjemplo.Bacheos))!;

    [Test]
    public void Cada_posicion_va_como_longitud_y_latitud()
    {
        var primera = Capa()["features"]![0]!["geometry"]!["coordinates"]![0]!.AsArray();
        Assert.That(primera.Select(n => n!.GetValue<double>()), Is.EqualTo(new[] { -58.4, -34.6 }));
    }

    [Test]
    public void Cada_elemento_lleva_su_tipo_y_su_geometria()
    {
        var elementos = Capa()["features"]!.AsArray();
        var tipos = elementos.Select(f => $"{f!["properties"]!["tipo"]}:{f["geometry"]!["type"]}").ToList();
        TestContext.Out.WriteLine(string.Join(", ", tipos));
        Assert.That(tipos, Is.EqualTo(new[]
            { "tramo:LineString", "tramo:LineString", "tramo:LineString", "bacheo:Point", "bacheo:Point" }));
    }

    [Test]
    public void El_tramo_sin_codigo_viaja_con_codigo_null_y_marcado_incompleto()
    {
        var tercero = Capa()["features"]![2]!["properties"]!;
        Assert.That(tercero["codigo"], Is.Null);
        Assert.That(tercero["incompleto"]!.GetValue<bool>(), Is.True);
    }

    [Test]
    public void La_capa_no_declara_SRC_y_una_linea_en_otro_SRID_no_se_entrega()
    {
        Assert.That(Capa().AsObject().ContainsKey("crs"), Is.False);
        var enMetros = new GeometryFactory(new PrecisionModel(), 5348)
            .CreateLineString([new Coordinate(5_600_000, 6_170_000), new Coordinate(5_605_000, 6_168_000)]);
        var tramo = CapaDeEjemplo.Tramos[0] with { Linea = enMetros };
        var error = Assert.Throws<ArgumentException>(() => CapaGeoJson.Serializar([tramo], []));
        TestContext.Out.WriteLine(error!.Message);
    }

    [Test]
    public void El_fixture_del_navegador_es_lo_que_sale_de_CSharp()
    {
        var fixture = File.ReadAllText(Path.Combine(CarpetaDelEjemplo(), "mapa-capa", "fixture", "capa.geojson"));
        Assert.That(fixture, Is.EqualTo(CapaGeoJson.Serializar(CapaDeEjemplo.Tramos, CapaDeEjemplo.Bacheos)),
            "el fixture quedó viejo: dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson");
    }

    // La carpeta del ejemplo, a partir de la ruta de este archivo fuente: tests/EJ-N9.6.Capa.Tests/ → ../../
    private static string CarpetaDelEjemplo([CallerFilePath] string aqui = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(aqui)!, "..", ".."));
}
