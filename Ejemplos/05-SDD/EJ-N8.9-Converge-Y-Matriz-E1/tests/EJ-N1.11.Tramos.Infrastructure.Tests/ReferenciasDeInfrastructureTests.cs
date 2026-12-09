namespace Tramos.Infrastructure.Tests;

/// <summary>
/// La regla de dependencia de Infrastructure, comprobada sobre lo compilado: implementa lo que piden Application
/// y Domain, y no conoce a la WebAPI ni a Contracts.
/// </summary>
public class ReferenciasDeInfrastructureTests
{
    [Test]
    public void Infrastructure_solo_depende_de_Application_y_Domain()
    {
        var capas = typeof(Tramos.Infrastructure.Capa).Assembly.GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(nombre => nombre.StartsWith("Tramos."));

        Assert.That(capas, Is.SubsetOf(new[] { "Tramos.Application", "Tramos.Domain" }));
    }
}
