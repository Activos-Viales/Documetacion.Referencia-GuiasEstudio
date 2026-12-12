using System.Net;
using System.Net.Http.Json;
using Tramos.Contracts;

namespace Tramos.Panel.Api;

/// <summary>
/// El panel habla con la API por HTTP, como cualquier otro cliente: no referencia Application ni Domain (sólo
/// Contracts). Por eso las reglas del bacheo las decide la API, y el panel muestra lo que ella responde.
/// La dirección de la API sale de la configuración («Api:BaseUrl»); en desarrollo, la del equipo (loopback).
/// </summary>
public class ClienteDeBacheos
{
    private readonly HttpClient _http;

    public ClienteDeBacheos(HttpClient http) => _http = http;

    /// <summary>La lista de bacheos, o null si la API no respondió.</summary>
    public async Task<IReadOnlyList<BacheoResponse>?> TodosAsync(CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<BacheoResponse>>("api/bacheos", ct);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    /// <summary>El alta: Guardado con el Id del bacheo, Rechazado con lo que dijo la API, o SinRespuesta.</summary>
    public async Task<ResultadoDelAlta> AltaAsync(AltaDeBacheoRequest pedido, CancellationToken ct = default)
    {
        HttpResponseMessage respuesta;
        try
        {
            respuesta = await _http.PostAsJsonAsync("api/bacheos", pedido, ct);
        }
        catch (HttpRequestException)
        {
            return new ResultadoDelAlta.SinRespuesta();
        }

        using (respuesta)
        {
            if (respuesta.StatusCode == HttpStatusCode.Created && respuesta.Headers.Location is { } ubicacion)
                return new ResultadoDelAlta.Guardado(Guid.Parse(ubicacion.Segments[^1]));

            return new ResultadoDelAlta.Rechazado(await Rechazo.LeerAsync(respuesta, ct));
        }
    }
}

/// <summary>Lo que pasó con un alta. El acuse sólo se da con Guardado: es el resultado, no la intención.</summary>
public abstract record ResultadoDelAlta
{
    public sealed record Guardado(Guid Id) : ResultadoDelAlta;

    public sealed record Rechazado(Rechazo Rechazo) : ResultadoDelAlta;

    public sealed record SinRespuesta : ResultadoDelAlta;
}
