using System.Text;
using System.Text.Json;
using NetTopologySuite.Geometries;

namespace Tramos.Capa;

/// <summary>Una fila de la capa publicada (la vista capa_tramos de EJ-N9.5), con su línea.</summary>
public sealed record TramoPublicado(
    Guid Id, string? Codigo, string? Superficie, bool Incompleto, double LargoDelDibujoM, LineString Linea);

/// <summary>Un bacheo con su ubicación. ILUSTRATIVO: en la base del caso el bacheo todavía no tiene geometría.</summary>
public sealed record BacheoEnMapa(Guid Id, string? Tramo, Point Punto);

/// <summary>
/// Lo que la API le entrega al mapa: la capa como GeoJSON (RFC 7946), con el tipo de cada elemento en sus propiedades.
/// El hermano de este archivo, del lado del navegador, es mapa-capa/src/capa.ts.
/// </summary>
public static class CapaGeoJson
{
    /// <summary>El tipo de medio que la API declara al entregar la capa.</summary>
    public const string TipoDeMedio = "application/geo+json";

    /// <summary>GeoJSON no lleva SRC: sus posiciones son longitud y latitud en WGS 84, el SRID 4326.</summary>
    public const int Srid = 4326;

    public static string Serializar(IEnumerable<TramoPublicado> tramos, IEnumerable<BacheoEnMapa> bacheos)
    {
        using var memoria = new MemoryStream();
        using (var w = new Utf8JsonWriter(memoria, new JsonWriterOptions { Indented = true }))
        {
            w.WriteStartObject();
            w.WriteString("type", "FeatureCollection");
            w.WriteStartArray("features");
            foreach (var t in tramos)
            {
                ExigirSrid(t.Linea, t.Codigo ?? t.Id.ToString());
                w.WriteStartObject();
                w.WriteString("type", "Feature");
                w.WriteStartObject("geometry");
                w.WriteString("type", "LineString");
                w.WriteStartArray("coordinates");
                foreach (var c in t.Linea.Coordinates) Posicion(w, c);
                w.WriteEndArray();
                w.WriteEndObject();
                w.WriteStartObject("properties");
                w.WriteString("tipo", "tramo");
                w.WriteString("id", t.Id);
                w.WriteString("codigo", t.Codigo);
                w.WriteString("superficie", t.Superficie);
                w.WriteBoolean("incompleto", t.Incompleto);
                w.WriteNumber("largoDelDibujoM", t.LargoDelDibujoM);
                w.WriteEndObject();
                w.WriteEndObject();
            }
            foreach (var b in bacheos)
            {
                ExigirSrid(b.Punto, b.Id.ToString());
                w.WriteStartObject();
                w.WriteString("type", "Feature");
                w.WriteStartObject("geometry");
                w.WriteString("type", "Point");
                w.WritePropertyName("coordinates");
                Posicion(w, b.Punto.Coordinate);
                w.WriteEndObject();
                w.WriteStartObject("properties");
                w.WriteString("tipo", "bacheo");
                w.WriteString("id", b.Id);
                w.WriteString("tramo", b.Tramo);
                w.WriteEndObject();
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteEndObject();
        }
        return Encoding.UTF8.GetString(memoria.ToArray()) + "\n";
    }

    // En NetTopologySuite, X es la longitud e Y la latitud. GeoJSON pide [longitud, latitud], en ese orden.
    private static void Posicion(Utf8JsonWriter w, Coordinate c)
    {
        w.WriteStartArray();
        w.WriteNumberValue(c.X);
        w.WriteNumberValue(c.Y);
        w.WriteEndArray();
    }

    private static void ExigirSrid(Geometry g, string quien)
    {
        if (g.SRID != Srid)
            throw new ArgumentException(
                $"La geometría de {quien} viene con SRID {g.SRID}; la capa del mapa va en {Srid}. Se mide en otro SRC, se entrega en 4326.");
    }
}
