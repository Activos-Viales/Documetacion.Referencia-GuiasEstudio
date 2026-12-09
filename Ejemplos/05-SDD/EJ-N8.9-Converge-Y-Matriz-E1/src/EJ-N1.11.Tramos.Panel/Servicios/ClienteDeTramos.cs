using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Tramos.Contracts;

namespace Tramos.Panel.Servicios;

/// <summary>
/// Cliente HTTP de la API de tramos (R-12). Manda el token de la sesión y devuelve lo que responde la API, sin validar
/// ni decidir nada: las reglas y los permisos están del otro lado.
/// </summary>
public sealed class ClienteDeTramos(HttpClient http, SesionDelPanel sesion)
{
    public Task<RespuestaDeLaApi<TramoRespuesta>> DarDeAltaAsync(AltaDeTramoPedido pedido, CancellationToken cancelacion = default) =>
        EnviarAsync<TramoRespuesta>(new HttpRequestMessage(HttpMethod.Post, "tramos") { Content = JsonContent.Create(pedido) }, cancelacion);

    public Task<RespuestaDeLaApi<TramoRespuesta>> ObtenerAsync(Guid id, CancellationToken cancelacion = default) =>
        EnviarAsync<TramoRespuesta>(new HttpRequestMessage(HttpMethod.Get, $"tramos/{id}"), cancelacion);

    public Task<RespuestaDeLaApi<TramoRespuesta[]>> ListarDeRutaAsync(string codigoRuta, CancellationToken cancelacion = default) =>
        EnviarAsync<TramoRespuesta[]>(
            new HttpRequestMessage(HttpMethod.Get, $"rutas/{Uri.EscapeDataString(codigoRuta)}/tramos"), cancelacion);

    private async Task<RespuestaDeLaApi<T>> EnviarAsync<T>(HttpRequestMessage pedido, CancellationToken cancelacion)
    {
        if (sesion.Ingreso)
            pedido.Headers.Authorization = new AuthenticationHeaderValue("Bearer", sesion.Token);

        using var respuesta = await http.SendAsync(pedido, cancelacion);
        if (respuesta.IsSuccessStatusCode)
            return new RespuestaDeLaApi<T>(respuesta.StatusCode, await respuesta.Content.ReadFromJsonAsync<T>(cancelacion), null);

        ProblemaDeLaApi? problema = null;
        if (respuesta.Content.Headers.ContentType?.MediaType == "application/problem+json")
            problema = await respuesta.Content.ReadFromJsonAsync<ProblemaDeLaApi>(cancelacion);
        return new RespuestaDeLaApi<T>(respuesta.StatusCode, default, problema);
    }
}

/// <summary>Lo que respondió la API: el valor si salió bien, o el estado y el problema si no.</summary>
public sealed record RespuestaDeLaApi<T>(HttpStatusCode Estado, T? Valor, ProblemaDeLaApi? Problema)
{
    public bool Exito => (int)Estado is >= 200 and < 300;

    /// <summary>Los motivos que la API informó para un campo (400 o 422), para mostrarlos junto a él (SC-005).</summary>
    public IReadOnlyList<string> MotivosDe(string campo) =>
        Problema?.Errors is { } errores && errores.TryGetValue(campo, out var motivos) ? motivos : [];

    /// <summary>Un texto para quien usa el panel cuando el rechazo no es de un campo.</summary>
    public string? Aviso => Estado switch
    {
        _ when Exito => null,
        HttpStatusCode.Unauthorized => "No identificado: ingresá con tu token.",
        HttpStatusCode.Forbidden => "Sin permiso: tu usuario no puede hacer esta operación.",
        HttpStatusCode.NotFound => "No encontrado.",
        _ => Problema?.Title ?? $"La API respondió {(int)Estado}.",
    };
}

/// <summary>El cuerpo <c>application/problem+json</c> de la API (RFC 9457).</summary>
public sealed record ProblemaDeLaApi(string? Title, int? Status, Dictionary<string, string[]>? Errors);
