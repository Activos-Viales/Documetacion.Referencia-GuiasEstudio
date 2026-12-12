using OllamaSharp;
using Tramos.Application.Bacheos;
using Tramos.Infrastructure.AI;
using Tramos.Infrastructure.Datos;

namespace Tramos.Tests;

/// <summary>
/// Con el servidor Ollama local de verdad. Categoría LLM: fuera de «dotnet test --filter "Category!=LLM"».
/// Sin IA__Endpoint o sin IA__Modelo, o si el servidor no responde, la prueba se salta con el motivo:
/// no hay valores por omisión. La respuesta del modelo no es determinista: lo que se afirma es lo
/// que el código garantiza, diga lo que diga el modelo.
/// </summary>
[Category("LLM")]
public class ConModeloTests
{
    [Test]
    public async Task ConElModelo_NingunDatoInventadoLlegaALaPropuesta()
    {
        var endpoint = Environment.GetEnvironmentVariable("IA__Endpoint");
        var modelo = Environment.GetEnvironmentVariable("IA__Modelo");
        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(modelo))
            Assert.Ignore("Sin IA__Endpoint o sin IA__Modelo: esta prueba no tiene valores por omisión.");
        using var sonda = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
        try { (await sonda.GetAsync(new Uri(new Uri(endpoint), "/api/version"))).EnsureSuccessStatusCode(); }
        catch (Exception ex) { Assert.Ignore($"Sin servidor Ollama local en {endpoint}: {ex.Message}"); }

        using var chat = new OllamaApiClient(new Uri(endpoint), modelo);
        var casoDeUso = new ProponerBacheoDesdeTexto(new ExtractorDeBacheo(chat), new TramosEnMemoria());

        var r = await casoDeUso.EjecutarAsync("Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.");

        TestContext.Out.WriteLine($"{modelo} en {endpoint}: {r}");
        Assert.That(r, Is.Not.TypeOf<ResultadoDeLaPropuesta.Lista>(), "el texto no dice el área: no puede quedar lista");
    }
}
