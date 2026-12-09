namespace Tramos.Application.Tests;

/// <summary>
/// La regla de dependencia de Application, comprobada sobre lo compilado: de las capas, sólo puede nombrar Domain.
/// </summary>
public class ReferenciasDeApplicationTests
{
    [Test]
    public void Application_solo_depende_de_Domain()
    {
        var capas = typeof(Tramos.Application.Capa).Assembly.GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(nombre => nombre.StartsWith("Tramos."));

        Assert.That(capas, Is.SubsetOf(new[] { "Tramos.Domain" }));
    }
}
