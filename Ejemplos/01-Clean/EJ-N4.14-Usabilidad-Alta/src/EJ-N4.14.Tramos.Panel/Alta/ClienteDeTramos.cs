using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Tramos.Contracts;

namespace Tramos.Panel.Alta;

/// <summary>
/// El panel le habla a la API por HTTP y sólo con el contrato (Panel → Contracts): manda un AltaDeTramoRequest y
/// recibe un TramoResponse o un ProblemDetails. Aquí, y sólo aquí, cada respuesta HTTP se traduce a un estado de la
/// pantalla. Las reglas del tramo no están aquí: las decide la API (el caso de uso y el dominio).
/// </summary>
public sealed class ClienteDeTramos(HttpClient http)
{
    public async Task<ResultadoDelAlta> DarDeAltaAsync(AltaDeTramoRequest pedido, CancellationToken ct = default)
    {
        HttpResponseMessage respuesta;
        try
        {
            respuesta = await http.PostAsJsonAsync("api/tramos", pedido, ct);
        }
        catch (HttpRequestException)
        {
            // Nadie escucha en la dirección de la API, o se cortó la conexión: no hubo respuesta.
            return new(EstadoDelAlta.Indisponible);
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            // Pasó el tiempo de espera del HttpClient sin respuesta.
            return new(EstadoDelAlta.Indisponible);
        }

        using (respuesta)
        {
            var codigo = (int)respuesta.StatusCode;
            switch (respuesta.StatusCode)
            {
                case HttpStatusCode.Created:
                    // El acuse sale del resultado: la API dijo que sí. El tramo se vuelve a leer de la ubicación que dio.
                    return new(EstadoDelAlta.Exito, await LeerAsync(respuesta.Headers.Location, ct), CodigoHttp: codigo);

                case HttpStatusCode.BadRequest:
                case HttpStatusCode.UnprocessableEntity:
                    var problema = await LeerProblemaAsync(respuesta, ct);
                    return new(EstadoDelAlta.ErrorDeEntrada,
                        Errores: new Dictionary<string, string[]>(problema?.Errors ?? new Dictionary<string, string[]>()),
                        Detalle: problema?.Detail,
                        CodigoHttp: codigo);

                case HttpStatusCode.Unauthorized:
                case HttpStatusCode.Forbidden:
                    return new(EstadoDelAlta.SinPermiso, CodigoHttp: codigo);

                case HttpStatusCode.BadGateway:
                case HttpStatusCode.ServiceUnavailable:
                case HttpStatusCode.GatewayTimeout:
                    return new(EstadoDelAlta.Indisponible, CodigoHttp: codigo);

                default:
                    return new(EstadoDelAlta.ErrorInesperado, CodigoHttp: codigo);
            }
        }
    }

    private async Task<TramoResponse?> LeerAsync(Uri? ubicacion, CancellationToken ct)
    {
        if (ubicacion is null) return null;
        try
        {
            return await http.GetFromJsonAsync<TramoResponse>(ubicacion, ct);
        }
        catch (Exception e) when (e is HttpRequestException or JsonException or TaskCanceledException)
        {
            return null;
        }
    }

    private static async Task<HttpValidationProblemDetails?> LeerProblemaAsync(HttpResponseMessage respuesta, CancellationToken ct)
    {
        try
        {
            return await respuesta.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(ct);
        }
        catch (Exception e) when (e is JsonException or NotSupportedException)
        {
            return null;
        }
    }
}
