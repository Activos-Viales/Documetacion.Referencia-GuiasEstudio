namespace Tramos.Domain.Tests;

/// <summary>
/// La regla de dependencia, comprobada sobre lo compilado. El compilador sólo frena una referencia prohibida
/// cuando forma un ciclo; esta prueba frena también las demás. Mira los ensamblados que Domain nombra en su
/// metadato: el compilador sólo nombra los que el código usa de verdad.
/// </summary>
public class ReferenciasDelDominioTests
{
    [Test]
    public void El_dominio_solo_usa_la_biblioteca_base_de_NET()
    {
        var referencias = typeof(Tramos.Domain.Capa).Assembly.GetReferencedAssemblies()
            .Select(r => r.Name!);

        // Ni otra capa (Tramos.*) ni un paquete (EF Core, ASP.NET Core): sólo System.*.
        Assert.That(referencias.Where(nombre => !nombre.StartsWith("System")), Is.Empty);
    }
}
