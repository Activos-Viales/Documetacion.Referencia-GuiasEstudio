using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// La superficie: lo que ve quien llama a la API. La API corre dentro del proceso de la prueba, sin puerto.
/// </summary>
public class SuperficieTests
{
    [Test]
    public async Task Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI()
    {
        await using var fabrica = new WebApplicationFactory<Program>();
        using var cliente = fabrica.CreateClient();

        var capas = await cliente.GetFromJsonAsync<string[]>("/capas");

        // Domain está en la lista aunque la WebAPI no lo referencia: llega por Application.
        Assert.That(capas, Is.EqualTo(new[] { "Domain", "Application", "Infrastructure", "Contracts" }));
    }

    [Test]
    public void Contracts_no_depende_de_ninguna_capa()
    {
        // Contracts se comparte con los clientes de la API: si nombrara una capa, el cliente la arrastraría.
        var capas = typeof(Tramos.Contracts.Capa).Assembly.GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(nombre => nombre.StartsWith("Tramos."));

        Assert.That(capas, Is.Empty);
    }
}
