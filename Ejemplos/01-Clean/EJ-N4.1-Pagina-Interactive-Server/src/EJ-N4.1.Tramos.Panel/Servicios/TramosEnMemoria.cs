using Tramos.Contracts;

namespace Tramos.Panel.Servicios;

/// <summary>
/// Los tramos que muestra la página, guardados en memoria. Usa el contrato que la API publica
/// (TramoResponse), así que la página ya tiene la forma que va a tener cuando los pida por HTTP.
/// Los datos de arranque siguen el diccionario del caso: código de ruta y orden, superficie del
/// catálogo y progresivas en kilómetros con tres decimales.
/// </summary>
public sealed class TramosEnMemoria
{
    private readonly List<TramoResponse> _tramos =
    [
        new(Guid.NewGuid(), "RN99990010", "Pavimentada", 0.000m, 12.500m),
        new(Guid.NewGuid(), "RN99990020", "NoPavimentada", 12.500m, 30.250m),
        new(Guid.NewGuid(), "RN99990030", "Pavimentada", 30.250m, 41.000m),
    ];

    private int _siguienteOrden = 40;

    public IReadOnlyList<TramoResponse> Todos => _tramos;

    /// <summary>Suma un tramo de prueba a continuación del último, de 5 km.</summary>
    public TramoResponse SumarDePrueba()
    {
        var desde = _tramos.Count == 0 ? 0.000m : _tramos[^1].ProgresivaDestinoKm;
        var tramo = new TramoResponse(
            Guid.NewGuid(), $"RN9999{_siguienteOrden:0000}", "Pavimentada", desde, desde + 5.000m);
        _siguienteOrden += 10;
        _tramos.Add(tramo);
        return tramo;
    }

    /// <summary>Quita el tramo con ese Id. Devuelve false si no estaba.</summary>
    public bool Quitar(Guid id) => _tramos.RemoveAll(t => t.Id == id) > 0;
}
