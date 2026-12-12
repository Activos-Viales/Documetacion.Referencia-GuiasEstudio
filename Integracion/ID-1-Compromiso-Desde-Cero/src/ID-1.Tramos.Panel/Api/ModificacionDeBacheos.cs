using System.Net;
using System.Net.Http.Json;
using Tramos.Contracts;

namespace Tramos.Panel.Api;

/// <summary>
/// El cliente de la modificación del bacheo (HC-6): leer uno, corregir su área y marcarlo reparado. Como los clientes
/// de EJ-N4.20 y EJ-N4.11, habla con la API por HTTP y sólo conoce Contracts: las reglas las decide la API, y el panel
/// muestra lo que ella responde. Devuelve el ResultadoDelEnvio y el Rechazo del cliente de tramos (EJ-N4.20).
/// </summary>
public class ModificacionDeBacheos
{
    private readonly HttpClient _http;

    public ModificacionDeBacheos(HttpClient http) => _http = http;

    /// <summary>El bacheo; null si no existe. SinRespuesta, si la API no respondió.</summary>
    public async Task<(bool SinRespuesta, BacheoResponse? Bacheo)> ObtenerAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            using var respuesta = await _http.GetAsync($"api/bacheos/{id}", ct);
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
                return (false, null);
            respuesta.EnsureSuccessStatusCode();
            return (false, await respuesta.Content.ReadFromJsonAsync<BacheoResponse>(ct));
        }
        catch (HttpRequestException)
        {
            return (true, null);
        }
    }

    public Task<ResultadoDelEnvio> CorregirAreaAsync(Guid id, CorreccionDeAreaRequest pedido, CancellationToken ct = default) =>
        EnviarAsync(() => _http.PutAsJsonAsync($"api/bacheos/{id}/area", pedido, ct), ct);

    public Task<ResultadoDelEnvio> MarcarReparadoAsync(Guid id, CancellationToken ct = default) =>
        EnviarAsync(() => _http.PostAsync($"api/bacheos/{id}/reparacion", content: null, ct), ct);

    private static async Task<ResultadoDelEnvio> EnviarAsync(Func<Task<HttpResponseMessage>> enviar, CancellationToken ct)
    {
        HttpResponseMessage respuesta;
        try
        {
            respuesta = await enviar();
        }
        catch (HttpRequestException)
        {
            return new ResultadoDelEnvio.SinRespuesta();
        }

        using (respuesta)
        {
            if (respuesta.IsSuccessStatusCode)
                return new ResultadoDelEnvio.Hecho(null);
            return new ResultadoDelEnvio.Rechazado(await Rechazo.LeerAsync(respuesta, ct));
        }
    }
}
