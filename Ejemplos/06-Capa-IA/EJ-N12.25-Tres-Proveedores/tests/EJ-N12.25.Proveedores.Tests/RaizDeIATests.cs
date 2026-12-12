using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tramos.Application.Bacheos;

namespace Tramos.Proveedores.Tests;

/// <summary>La raíz elige el adaptador por configuración y frena al arrancar lo que no alcanza.</summary>
public class RaizDeIATests
{
    private static ServiceProvider Armar(Dictionary<string, string?> variables) =>
        new ServiceCollection()
            .AddTramosConIA(new ConfigurationBuilder().AddInMemoryCollection(variables).Build())
            .BuildServiceProvider();

    [TestCase("ollama", "http://localhost:11435", null)]
    [TestCase("gemini", null, "clave-de-prueba")]
    [TestCase("claude", null, "clave-de-prueba")]
    public void CadaProveedor_TieneSuAdaptador(string proveedor, string? endpoint, string? clave)
    {
        using var sp = Armar(new()
        {
            ["IA:Proveedor"] = proveedor, ["IA:Endpoint"] = endpoint, ["IA:Modelo"] = "modelo-de-prueba", ["IA:Clave"] = clave,
        });

        var chat = sp.GetRequiredService<IChatClient>();
        var datos = chat.GetService<ChatClientMetadata>();

        TestContext.Out.WriteLine($"{proveedor}: ProviderName={datos?.ProviderName}, ProviderUri={datos?.ProviderUri}, DefaultModelId={datos?.DefaultModelId}");
        Assert.That(datos?.ProviderName, Is.Not.Null.And.Not.EqualTo("guion"));
    }

    [TestCase("gemini")]
    [TestCase("claude")]
    public void SinClave_NoArranca(string proveedor)
    {
        using var sp = Armar(new() { ["IA:Proveedor"] = proveedor, ["IA:Modelo"] = "modelo-de-prueba" });

        var ex = Assert.Throws<OptionsValidationException>(() => _ = sp.GetRequiredService<IOptions<OpcionesDeProveedor>>().Value);
        TestContext.Out.WriteLine(ex!.Message);
        Assert.That(ex.Message, Does.Contain("IA__Clave"));
    }

    [Test]
    public void ProveedorDesconocido_NoArranca()
    {
        using var sp = Armar(new() { ["IA:Proveedor"] = "openai" });

        var ex = Assert.Throws<OptionsValidationException>(() => _ = sp.GetRequiredService<IOptions<OpcionesDeProveedor>>().Value);
        Assert.That(ex!.Message, Does.Contain("IA__Proveedor"));
    }

    [Test]
    public async Task ConElGuion_LaReglaPideElDatoQueElModeloInvento()
    {
        using var sp = Armar(new() { ["IA:Proveedor"] = "guion" });
        using var alcance = sp.CreateScope();
        var casoDeUso = alcance.ServiceProvider.GetRequiredService<ProponerBacheoDesdeTexto>();

        var r = await casoDeUso.EjecutarAsync("Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.");

        Assert.That(r, Is.TypeOf<ResultadoDeLaPropuesta.Faltan>());
        Assert.That(((ResultadoDeLaPropuesta.Faltan)r).Datos, Is.EqualTo(new[] { "área" }));
    }
}
