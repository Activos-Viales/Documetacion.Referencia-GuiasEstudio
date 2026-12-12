using System.Net;
using System.Net.Http.Json;
using Tramos.Contracts;
using Tramos.Panel.Datos;

namespace Tramos.Panel.Api;

/// <summary>
/// El panel habla con la API por HTTP, como cualquier otro cliente: no referencia Application ni Domain (sólo
/// Contracts). Las reglas del tramo las decide la API; el panel muestra lo que ella responde.
/// La dirección de la API sale de la configuración («Api:BaseUrl»); en desarrollo, la del mismo equipo (loopback).
/// </summary>
public class ClienteDeTramos
{
    private readonly HttpClient _http;

    public ClienteDeTramos(HttpClient http) => _http = http;

    /// <summary>Una página de la lista, como la pide la dirección del panel; null si la API no respondió bien.</summary>
    public async Task<PaginaDeTramosResponse?> PaginaAsync(EstadoDeLaLista estado, CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<PaginaDeTramosResponse>(estado.ConsultaDeLaApi, ct);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    /// <summary>Un tramo por su Id. SinRespuesta si la API no respondió; Tramo en null si no existe.</summary>
    public async Task<(bool SinRespuesta, TramoResponse? Tramo)> ObtenerAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            using var respuesta = await _http.GetAsync($"api/tramos/{id}", ct);
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
                return (false, null);
            respuesta.EnsureSuccessStatusCode();
            return (false, await respuesta.Content.ReadFromJsonAsync<TramoResponse>(ct));
        }
        catch (HttpRequestException)
        {
            return (true, null);
        }
    }

    public Task<ResultadoDelEnvio> AltaAsync(AltaDeTramoRequest pedido, CancellationToken ct = default) =>
        EnviarAsync(() => _http.PostAsJsonAsync("api/tramos", pedido, ct), ct);

    public Task<ResultadoDelEnvio> ModificarAsync(Guid id, ModificacionDeTramoRequest pedido, CancellationToken ct = default) =>
        EnviarAsync(() => _http.PutAsJsonAsync($"api/tramos/{id}", pedido, ct), ct);

    public Task<ResultadoDelEnvio> DarDeBajaAsync(Guid id, CancellationToken ct = default) =>
        EnviarAsync(() => _http.DeleteAsync($"api/tramos/{id}", ct), ct);

    /// <summary>Un envío que cambia algo: sólo un 2xx es Hecho. Lo demás es Rechazado (con lo que dijo la API) o SinRespuesta.</summary>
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
                return new ResultadoDelEnvio.Hecho(respuesta.Headers.Location);
            return new ResultadoDelEnvio.Rechazado(await Rechazo.LeerAsync(respuesta, ct));
        }
    }
}

/// <summary>Lo que pasó con un envío. El acuse sólo se da con Hecho: es el resultado, no la intención.</summary>
public abstract record ResultadoDelEnvio
{
    /// <summary>Hecho; en un alta, con la ubicación del recurso nuevo que devolvió el servidor.</summary>
    public sealed record Hecho(Uri? Ubicacion) : ResultadoDelEnvio;

    public sealed record Rechazado(Rechazo Rechazo) : ResultadoDelEnvio;

    public sealed record SinRespuesta : ResultadoDelEnvio;
}
