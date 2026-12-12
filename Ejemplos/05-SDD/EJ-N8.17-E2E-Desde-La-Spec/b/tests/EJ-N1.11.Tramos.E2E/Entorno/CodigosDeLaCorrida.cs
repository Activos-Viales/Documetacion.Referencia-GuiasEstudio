using System.Net.Http.Headers;
using System.Text.Json;

namespace Tramos.E2E.Entorno;

/// <summary>
/// Reparte códigos de tramo libres de <see cref="Ruta"/> para que corridas seguidas no choquen (E-13, SC-004). La
/// lista de ocupados se lee una vez, como preparación: no decide si un caso pasa (FR-003).
/// </summary>
public sealed class CodigosDeLaCorrida(Uri api, PersonaSimulada consulta)
{
    /// <summary>La carga quien levanta el sistema (quickstart.md, paso 1).</summary>
    public const string Ruta = "RN9999";

    private const int CantidadPorRuta = 10_000;

    private readonly Lock candado = new();
    private readonly HashSet<string> entregados = [];
    private HashSet<string>? ocupados;
    private int proximo;

    public string Siguiente()
    {
        lock (candado)
        {
            if (ocupados is null)
            {
                ocupados = LeerOcupados();
                proximo = Random.Shared.Next(CantidadPorRuta);
            }

            for (var i = 0; i < CantidadPorRuta; i++)
            {
                var codigo = $"{Ruta}{(proximo + i) % CantidadPorRuta:D4}";
                if (ocupados.Contains(codigo) || !entregados.Add(codigo))
                    continue;

                proximo = (proximo + i + 1) % CantidadPorRuta;
                return codigo;
            }
        }

        Assert.Fail($"No quedan códigos libres en {Ruta}: levantá el sistema desde cero (`docker compose down -v`)");
        return null!;
    }

    private HashSet<string> LeerOcupados()
    {
        using var http = new HttpClient { BaseAddress = api, Timeout = TimeSpan.FromSeconds(20) };
        using var pedido = new HttpRequestMessage(HttpMethod.Get, $"rutas/{Ruta}/tramos");
        pedido.Headers.Authorization = new AuthenticationHeaderValue("Bearer", consulta.Token);
        using var respuesta = http.Send(pedido);
        if (!respuesta.IsSuccessStatusCode)
            Assert.Fail($"Preparación: GET rutas/{Ruta}/tramos respondió {(int)respuesta.StatusCode}.");

        using var cuerpo = JsonDocument.Parse(respuesta.Content.ReadAsStream());
        return cuerpo.RootElement.EnumerateArray()
            .Select(tramo => tramo.GetProperty("codigo").GetString())
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);
    }
}
