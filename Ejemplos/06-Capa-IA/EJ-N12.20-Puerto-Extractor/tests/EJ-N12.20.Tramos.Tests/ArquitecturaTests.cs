using Tramos.Application.Bacheos;
using Tramos.Domain;
using Tramos.Infrastructure.AI;

namespace Tramos.Tests;

/// <summary>
/// La regla de dependencia aplicada a la IA: sólo Infrastructure referencia los paquetes de IA.
/// Mira los ensamblados compilados: si una capa usa un tipo de esos paquetes, la referencia aparece.
/// </summary>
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
        Assert.That(ReferenciasDeIA(typeof(ProponerBacheoDesdeTexto)), Is.Empty);

    [Test]
    public void WebAPI_NoReferenciaIA() =>
        Assert.That(ReferenciasDeIA(typeof(Program)), Is.Empty);

    [Test]
    public void Infrastructure_EsLaQueReferenciaIA() =>
        Assert.That(ReferenciasDeIA(typeof(ExtractorDeBacheo)), Is.Not.Empty);
}
