using System.Text.Json;
using Tramos.Panel.Mapa;

namespace Tramos.Panel.Api;

/// <summary>Lo que la página recibe: la capa para el mapa y los tramos que la API dejó afuera por no tener dibujo.</summary>
public sealed record CapaTraida(CapaParaElMapa Capa, string SinDibujo);

/// <summary>
/// Propio de ID-3. Pide la capa publicada a la API (GET api/capa, con la cookie de la sesión, como los demás clientes)
/// y la traduce a CapaParaElMapa, el dato del puerto del mapa (EJ-N9.7): un tramo con sus puntos, en latitud y longitud.
/// GeoJSON trae las posiciones en [longitud, latitud]: el cambio de orden se hace aquí, una sola vez.
/// </summary>
public sealed class ClienteDeLaCapa(HttpClient http)
{
    public async Task<CapaTraida> TraerAsync(CancellationToken cancelacion = default)
    {
        using var respuesta = await http.GetAsync("api/capa", cancelacion);
        respuesta.EnsureSuccessStatusCode();
        var sinDibujo = respuesta.Headers.TryGetValues("X-Tramos-Sin-Dibujo", out var valores) ? string.Join(",", valores) : "";

        await using var cuerpo = await respuesta.Content.ReadAsStreamAsync(cancelacion);
        using var geoJson = await JsonDocument.ParseAsync(cuerpo, cancellationToken: cancelacion);
        var tramos = new List<TramoDelMapa>();
        foreach (var elemento in geoJson.RootElement.GetProperty("features").EnumerateArray())
        {
            var propiedades = elemento.GetProperty("properties");
            if (propiedades.GetProperty("tipo").GetString() != "tramo")
                continue;
            var codigo = propiedades.GetProperty("codigo");
            var puntos = elemento.GetProperty("geometry").GetProperty("coordinates").EnumerateArray()
                .Select(p => new PuntoDelMapa(Latitud: p[1].GetDouble(), Longitud: p[0].GetDouble()))
                .ToList();
            tramos.Add(new TramoDelMapa(
                propiedades.GetProperty("id").GetGuid(),
                codigo.ValueKind == JsonValueKind.Null ? null : codigo.GetString(),
                puntos));
        }
        return new CapaTraida(new CapaParaElMapa(tramos), sinDibujo);
    }
}
