using Tramos.Application.Bacheos;
using Tramos.Infrastructure.AI;
using Tramos.Infrastructure.Datos;

namespace Tramos.Proveedores.Tests;

/// <summary>
/// Con un modelo de verdad. Categoría LLM: fuera de «dotnet test --filter "Category!=LLM"». Cada proveedor
/// tiene además su categoría (Ollama, Gemini, Claude) para correrlo solo. La respuesta no es determinista:
/// lo que se afirma es lo que garantiza el código, diga lo que diga el modelo.
/// Gemini y Claude necesitan la clave propia de cada uno en IA__Clave; sin ella, la prueba se salta.
/// </summary>
[Category("LLM")]
public class ConModeloTests
{
    private const string SinArea = "Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.";
    private const string FueraDelTramo = "Anotá un bacheo de 0,5 m² en el km 13 del tramo RN99990020.";

    private static string? Variable(string nombre) => Environment.GetEnvironmentVariable(nombre);

    private static async Task NingunDatoInventadoQuedaListo(OpcionesDeProveedor ia)
    {
        var casoDeUso = new ProponerBacheoDesdeTexto(new ExtractorDeBacheo(RaizDeIA.CrearCliente(ia)), new TramosEnMemoria());
        foreach (var texto in new[] { SinArea, FueraDelTramo })
        {
            var r = await casoDeUso.EjecutarAsync(texto);
            var final = r is ResultadoDeLaPropuesta.Faltan f ? $"Faltan: {string.Join(", ", f.Datos)}" : r.ToString();
            TestContext.Out.WriteLine($"{ia.Proveedor} ({ia.Modelo}): «{texto}» → {final}");
            Assert.That(r, Is.Not.TypeOf<ResultadoDeLaPropuesta.Lista>(), "ni el área que falta ni el km fuera del tramo pueden quedar listos");
        }
    }

    [Test, Category("Ollama")]
    public async Task Ollama()
    {
        var endpoint = Variable("IA__Endpoint") ?? "http://localhost:11435";
        using var sonda = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
        try { (await sonda.GetAsync(new Uri(new Uri(endpoint), "/api/version"))).EnsureSuccessStatusCode(); }
        catch (Exception ex) { Assert.Ignore($"Sin servidor Ollama local en {endpoint}: {ex.Message}"); }

        await NingunDatoInventadoQuedaListo(new OpcionesDeProveedor
        {
            Proveedor = "ollama", Endpoint = endpoint, Modelo = Variable("IA__Modelo") ?? "qwen3.5:4b", Contexto = 8192,
        });
    }

    [Test, Category("Gemini")]
    public Task Gemini() => ConClave("gemini");

    [Test, Category("Claude")]
    public Task Claude() => ConClave("claude");

    private static async Task ConClave(string proveedor)
    {
        var clave = Variable("IA__Clave");
        var modelo = Variable("IA__Modelo");
        if (string.IsNullOrWhiteSpace(clave) || string.IsNullOrWhiteSpace(modelo))
            Assert.Ignore($"Sin IA__Clave o IA__Modelo para {proveedor}: hace falta la clave propia de cada uno.");

        await NingunDatoInventadoQuedaListo(new OpcionesDeProveedor
        {
            Proveedor = proveedor, Endpoint = Variable("IA__Endpoint"), Modelo = modelo, Clave = clave,
        });
    }
}
