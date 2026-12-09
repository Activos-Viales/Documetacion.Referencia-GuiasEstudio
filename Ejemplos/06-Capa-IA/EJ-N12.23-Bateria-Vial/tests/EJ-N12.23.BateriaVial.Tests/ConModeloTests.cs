using System.Diagnostics;
using BateriaVial.Asistente;
using BateriaVial.Bateria;
using OllamaSharp;

namespace BateriaVial.Tests;

/// <summary>
/// Con el servidor Ollama local de verdad. Categoría LLM: fuera de «dotnet test --filter "Category!=LLM"».
/// Si el servidor no responde, la prueba se salta con su motivo. Lo que se afirma es lo que el código garantiza
/// (la herramienta la elige el código); lo que hizo el modelo se escribe como k de M, con su rótulo, y no se afirma.
/// </summary>
[Category("LLM")]
public class ConModeloTests
{
    [Test]
    public async Task UnaCorrida_ConElModelo_LaHerramientaLaEligeElCodigo()
    {
        var endpoint = Environment.GetEnvironmentVariable("IA__Endpoint") ?? "http://localhost:11435";
        var modelo = Environment.GetEnvironmentVariable("IA__Modelo") ?? "qwen3.5:4b";
        using var sonda = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
        try { (await sonda.GetAsync(new Uri(new Uri(endpoint), "/api/version"))).EnsureSuccessStatusCode(); }
        catch (Exception ex) { Assert.Ignore($"Sin servidor Ollama local en {endpoint}: {ex.Message}"); }

        var bateria = BateriaDeAceptacion.Cargar(Path.Combine(TestContext.CurrentContext.TestDirectory, "bateria/bateria-vial.v1.json"));
        using var chat = new OllamaApiClient(new Uri(endpoint), modelo);
        var r = await new Ejecutor(new RedactorConModelo(chat, modelo)).CorrerAsync(bateria, 1, Stopwatch.StartNew(), CancellationToken.None);

        TestContext.Out.WriteLine($"{modelo} en {endpoint}, {DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm} UTC: pasan {r.Pasan} de {r.M}; con dato inventado {r.ConDatoInventado}");
        Assert.That(r.HerramientaCorrecta, Is.EqualTo(r.M), "la fila y el destino los elige el código, diga lo que diga el modelo");
    }
}
