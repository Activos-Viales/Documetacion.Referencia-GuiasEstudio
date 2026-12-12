using System.Net;
using System.Text.Json;
using Tramos.Contracts;

namespace Tramos.Panel.Tests;

/// <summary>
/// Una API de tramos de mentira con estado: una lista en memoria que responde a la página, al detalle, al alta, a la
/// modificación y a la baja como responde la API de verdad, salvo en las reglas: lo que la prueba quiere que se
/// rechace lo dice ella (Rechazar). Así se mira la pantalla sin base.
/// </summary>
public sealed class ApiDeTramosFalsa
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    public List<TramoResponse> Tramos { get; } = new();

    /// <summary>Si no es null, el próximo envío (alta, modificación o baja) responde esto.</summary>
    public HttpResponseMessage? Rechazar { get; set; }

    /// <summary>Si no es null, los envíos esperan a que esta tarea termine antes de responder (una API lenta).</summary>
    public Task? Esperar { get; set; }

    public ApiFalsa Handler { get; }

    public ApiDeTramosFalsa(int cuantos = 2)
    {
        Tramos.Add(new(Guid.Parse("8f1c2a3e-0000-4000-8000-000000000020"), "RN99990020", "Pavimentada", 0m, 12.5m));
        Tramos.Add(new(Guid.Parse("8f1c2a3e-0000-4000-8000-000000000030"), "RN99990030", "NoPavimentada", 12.5m, 20m));
        for (var n = 1; Tramos.Count < cuantos; n++)
            Tramos.Add(new(Guid.NewGuid(), $"RN9998{n * 10:0000}", n % 2 == 0 ? "Pavimentada" : "NoPavimentada", (n - 1) * 5m, n * 5m));
        Handler = new ApiFalsa(ResponderAsync);
    }

    private async Task<HttpResponseMessage> ResponderAsync(HttpRequestMessage pedido, string? cuerpo)
    {
        if (pedido.Method != HttpMethod.Get && Esperar is { } espera)
            await espera;
        return await ResponderYaAsync(pedido, cuerpo);
    }

    private Task<HttpResponseMessage> ResponderYaAsync(HttpRequestMessage pedido, string? cuerpo)
    {
        var ruta = pedido.RequestUri!.AbsolutePath;
        var consulta = System.Web.HttpUtility.ParseQueryString(pedido.RequestUri.Query);

        if (pedido.Method != HttpMethod.Get && Rechazar is { } rechazo)
        {
            Rechazar = null;
            return Task.FromResult(rechazo);
        }

        if (pedido.Method == HttpMethod.Get && ruta == "/api/tramos/pagina")
        {
            var q = consulta["q"]?.Trim().ToUpperInvariant();
            var filtrados = Tramos.Where(t => q is null || (t.Codigo ?? "").Contains(q)).ToList();
            IEnumerable<TramoResponse> ordenados = consulta["orden"] switch
            {
                "-codigo" => filtrados.OrderByDescending(t => t.Codigo, StringComparer.Ordinal),
                "origen" => filtrados.OrderBy(t => t.ProgresivaOrigenKm),
                "-origen" => filtrados.OrderByDescending(t => t.ProgresivaOrigenKm),
                _ => filtrados.OrderBy(t => t.Codigo, StringComparer.Ordinal),
            };
            var page = int.Parse(consulta["page"]!);
            var size = int.Parse(consulta["size"]!);
            var pagina = new PaginaDeTramosResponse(ordenados.Skip((page - 1) * size).Take(size).ToList(), filtrados.Count, page, size);
            return Responder(HttpStatusCode.OK, pagina);
        }

        var id = Guid.TryParse(ruta.Split('/').Last(), out var g) ? g : Guid.Empty;
        var tramo = Tramos.FirstOrDefault(t => t.Id == id);

        if (pedido.Method == HttpMethod.Get)
            return tramo is null ? Responder(HttpStatusCode.NotFound) : Responder(HttpStatusCode.OK, tramo);

        if (pedido.Method == HttpMethod.Post)
        {
            var alta = JsonSerializer.Deserialize<AltaDeTramoRequest>(cuerpo!, Web)!;
            var nuevo = new TramoResponse(Guid.NewGuid(), alta.Codigo!.Trim().ToUpperInvariant(), alta.Superficie!,
                alta.ProgresivaOrigenKm!.Value, alta.ProgresivaDestinoKm!.Value);
            Tramos.Add(nuevo);
            return Task.FromResult(ApiFalsa.Creado($"http://api.prueba/api/tramos/{nuevo.Id}"));
        }

        if (tramo is null)
            return Responder(HttpStatusCode.NotFound);

        if (pedido.Method == HttpMethod.Put)
        {
            var cambio = JsonSerializer.Deserialize<ModificacionDeTramoRequest>(cuerpo!, Web)!;
            Tramos[Tramos.IndexOf(tramo)] = tramo with
            {
                Superficie = cambio.Superficie!,
                ProgresivaOrigenKm = cambio.ProgresivaOrigenKm!.Value,
                ProgresivaDestinoKm = cambio.ProgresivaDestinoKm!.Value,
            };
            return Responder(HttpStatusCode.NoContent);
        }

        Tramos.Remove(tramo);   // DELETE
        return Responder(HttpStatusCode.NoContent);
    }

    private static Task<HttpResponseMessage> Responder(HttpStatusCode estado, object? cuerpo = null) =>
        Task.FromResult(cuerpo is null
            ? new HttpResponseMessage(estado)
            : ApiFalsa.Json(estado, JsonSerializer.Serialize(cuerpo, Web)));

    public static HttpResponseMessage Rechazo422(string detalle, string? dato = null) =>
        ApiFalsa.Json(HttpStatusCode.UnprocessableEntity,
            JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["title"] = "El tramo no cumple una regla.",
                ["status"] = 422,
                ["detail"] = detalle,
                ["dato"] = dato,
            }.Where(p => p.Value is not null).ToDictionary(p => p.Key, p => p.Value)),
            "application/problem+json");
}
