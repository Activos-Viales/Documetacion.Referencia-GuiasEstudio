namespace Componentes.Tests;

/// <summary>
/// El asistente: lo cargado se conserva al volver un paso, «Anterior» no existe en el primero y,
/// mientras el acto corre, el botón queda deshabilitado, con su rótulo de curso y sin spinner.
/// </summary>
public class WizardTests
{
    [Test]
    public void Lo_cargado_se_conserva_al_volver_un_paso()
    {
        using var ctx = new BunitContext();
        var cut = ctx.Render<AltaDePrueba>();

        cut.Find("#dato").Change("RN99990020");
        cut.Find("[data-accion=siguiente]").Click();

        Assert.That(cut.Find(".wizard__contador").TextContent, Is.EqualTo("Paso 2 de 2"));
        Assert.That(cut.FindAll("#dato"), Is.Empty, "el paso 1 no se dibuja en el paso 2");

        cut.Find("[data-accion=anterior]").Click();

        Assert.That(cut.Find("#dato").GetAttribute("value"), Is.EqualTo("RN99990020"));
    }

    [Test]
    public void En_el_primer_paso_Anterior_esta_deshabilitado()
    {
        using var ctx = new BunitContext();
        var cut = ctx.Render<AltaDePrueba>();

        Assert.That(cut.Find("[data-accion=anterior]").HasAttribute("disabled"), Is.True);
        Assert.That(cut.Find("li.is-active").TextContent, Does.Contain("Uno"));
    }

    [Test]
    public void En_curso_el_boton_queda_deshabilitado_sin_spinner()
    {
        using var ctx = new BunitContext();
        var cut = ctx.Render<AltaDePrueba>(p => p.Add(x => x.PasoInicial, 2).Add(x => x.EnCurso, true));

        var confirmar = cut.Find("[data-accion=confirmar]");
        Assert.That(confirmar.HasAttribute("disabled"), Is.True);
        Assert.That(confirmar.GetAttribute("aria-busy"), Is.EqualTo("true"));
        Assert.That(confirmar.TextContent, Is.EqualTo("Confirmando…"));
        Assert.That(cut.Find("[data-accion=anterior]").HasAttribute("disabled"), Is.True);
        Assert.That(cut.FindAll("[class*=spinner]"), Is.Empty);
    }
}
