using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tramos.Infrastructure;
using Tramos.Infrastructure.AI;

namespace Tramos.Tests;

/// <summary>El proveedor y el modelo salen de la configuración. Ninguna prueba llama a un servidor.</summary>
public class ConfiguracionDeIATests
{
    private static ServiceProvider Componer(Dictionary<string, string?> valores) =>
        new ServiceCollection()
            .AddInfrastructure(new ConfigurationBuilder().AddInMemoryCollection(valores).Build())
            .BuildServiceProvider();

    [Test]
    public void ConOllama_ElModeloSaleDeLaConfiguracion()
    {
        using var sp = Componer(new()
        {
            ["IA:Proveedor"] = "ollama",
            ["IA:Endpoint"] = "http://localhost:11435",
            ["IA:Modelo"] = "qwen3.5:4b",
        });

        var metadatos = sp.GetRequiredService<IChatClient>().GetService<ChatClientMetadata>();

        Assert.That(metadatos?.ProviderName, Is.EqualTo("ollama"));
        Assert.That(metadatos?.DefaultModelId, Is.EqualTo("qwen3.5:4b"));
    }

    [Test]
    public void ConOllama_SinEndpoint_NoArranca()
    {
        using var sp = Componer(new() { ["IA:Proveedor"] = "ollama", ["IA:Modelo"] = "qwen3.5:4b" });

        var ex = Assert.Throws<OptionsValidationException>(() => _ = sp.GetRequiredService<IOptions<OpcionesDeIA>>().Value);
        Assert.That(ex!.Message, Does.Contain("IA__Endpoint es obligatorio"));
    }

    [Test]
    public void SinProveedor_NoArranca()
    {
        using var sp = Componer(new());

        Assert.Throws<OptionsValidationException>(() => _ = sp.GetRequiredService<IOptions<OpcionesDeIA>>().Value);
    }
}
