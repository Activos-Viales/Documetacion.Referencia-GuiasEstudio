using Tramos.Application.Bacheos;
using Tramos.Domain;
using Tramos.Infrastructure.AI;

namespace Tramos.Tests;

/// <summary>La regla de dependencia de EJ-N12.20, que sigue valiendo con herramientas: sólo Infrastructure referencia IA.</summary>
public class ArquitecturaTests
{
    private static readonly string[] PaquetesDeIA = ["Microsoft.Extensions.AI", "OllamaSharp"];

    private static string[] ReferenciasDeIA(Type tipoDeLaCapa) =>
        tipoDeLaCapa.Assembly.GetReferencedAssemblies()
            .Select(a => a.Name ?? "")
            .Where(n => PaquetesDeIA.Any(p => n.StartsWith(p, StringComparison.Ordinal)))
            .ToArray();

    [Test]
    public void Domain_NoReferenciaIA() =>
        Assert.That(ReferenciasDeIA(typeof(Bacheo)), Is.Empty);

    [Test]
    public void Application_NoReferenciaIA() =>
        Assert.That(ReferenciasDeIA(typeof(RegistrarBacheo)), Is.Empty);

    [Test]
    public void WebAPI_NoReferenciaIA() =>
        Assert.That(ReferenciasDeIA(typeof(Program)), Is.Empty);

    [Test]
    public void Infrastructure_EsLaQueReferenciaIA() =>
        Assert.That(ReferenciasDeIA(typeof(HerramientasDelInspector)), Is.Not.Empty);
}
