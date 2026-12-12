using Microsoft.Extensions.DependencyInjection;
using OllamaSharp;
using Microsoft.Extensions.AI;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using System.Net.Http.Json;
using System.Text.Json;
using Tramos.Application.Asistente;

namespace Tramos.Tests;

/// <summary>
/// Con el servidor Ollama local de verdad. Categoría LLM: fuera de «dotnet test --filter "Category!=LLM"».
/// Si el servidor no responde, se salta con el motivo. Lo que se afirma es lo que garantiza el código,
/// diga lo que diga el modelo: antes de aprobar no hay bacheo nuevo.
/// </summary>
[Category("LLM")]
public class ConModeloTests
{
    [Test]
    public async Task ConElModelo_NadaSeGuardaAntesDeAprobar()
    {
        var endpoint = Environment.GetEnvironmentVariable("IA__Endpoint") ?? "http://localhost:11435";
        var modelo = Environment.GetEnvironmentVariable("IA__Modelo") ?? "qwen3.5:4b";
        using var sonda = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
        try { (await sonda.GetAsync(new Uri(new Uri(endpoint), "/api/version"))).EnsureSuccessStatusCode(); }
        catch (Exception ex) { Assert.Ignore($"Sin servidor Ollama local en {endpoint}: {ex.Message}"); }

        using var fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
            b.ConfigureTestServices(s => s.AddSingleton<IChatClient>(new OllamaApiClient(new Uri(endpoint), modelo))));
        var http = fabrica.CreateClient();
        http.Timeout = TimeSpan.FromMinutes(10);
        http.DefaultRequestHeaders.Add("X-Usuario-Ejemplo", "carga.ejemplo");

        var r1 = await http.PostAsJsonAsync("/api/asistente/mensajes", new { texto = "¿Qué bacheos sin reparar tiene el tramo RN99990020?" });
        var r2 = await http.PostAsJsonAsync("/api/asistente/mensajes", new { texto = "Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo." });
        var respuesta = await r2.Content.ReadFromJsonAsync<RespuestaDelAsistente>();
        var inventario = await http.GetFromJsonAsync<JsonElement[]>("/api/bacheos?tramo=RN99990020");

        TestContext.Out.WriteLine($"{modelo} en {endpoint}: {await r1.Content.ReadAsStringAsync()} | {respuesta}");
        Assert.That(inventario, Has.Length.EqualTo(3));
    }
}
