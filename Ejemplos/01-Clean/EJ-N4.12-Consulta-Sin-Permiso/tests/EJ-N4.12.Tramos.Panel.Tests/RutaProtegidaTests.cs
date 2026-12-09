using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts.Cuentas;
using Tramos.Panel.Components;

namespace Tramos.Panel.Tests;

/// <summary>
/// Lo que dibuja el enrutador (AuthorizeRouteView) cuando la página pide una política que la cuenta no cumple: el
/// contenido de NotAuthorized. Con bUnit no hay pipeline de ASP.NET Core, así que se ve lo que el enrutador decide
/// solo, como en el ruteo interactivo. Con el servidor de verdad responde antes AccessDeniedPath (VistaPorNivelTests).
/// La autorización de bUnit es de prueba: la cuenta cumple las políticas que se le dicen.
/// </summary>
public class RutaProtegidaTests
{
    private BunitContext ctx = null!;

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        ctx.Services.AddSingleton<AntiforgeryStateProvider, TokenDePrueba>();
        ctx.Services.AddHttpClient();
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<Routes> Ir(string ruta)
    {
        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo(ruta);
        return ctx.Render<Routes>();
    }

    [Test]
    public void Con_sesion_y_sin_la_politica_el_enrutador_dibuja_sin_permiso()
    {
        ctx.AddAuthorization().SetAuthorized("consulta").SetRoles(Niveles.Consulta).SetPolicies(Politicas.Lectura);

        var cut = Ir("tramos/nuevo");

        NUnit.Framework.TestContext.Out.WriteLine($"tramos/nuevo · Consulta -> #sin-permiso: {(cut.FindAll("#sin-permiso").Count == 1 ? "sí" : "no")}; formulario del alta: {(cut.FindAll("#codigo").Count == 1 ? "sí" : "no")}");
        Assert.That(cut.FindAll("#sin-permiso"), Has.Count.EqualTo(1));
        Assert.That(cut.FindAll("#codigo"), Is.Empty, "el formulario del alta no se dibuja");
    }

    [Test]
    public void Con_la_politica_el_enrutador_dibuja_el_formulario()
    {
        ctx.AddAuthorization().SetAuthorized("carga").SetRoles(Niveles.Carga)
            .SetPolicies(Politicas.Lectura, Politicas.AltaYModificacion);

        var cut = Ir("tramos/nuevo");

        NUnit.Framework.TestContext.Out.WriteLine($"tramos/nuevo · Carga -> #sin-permiso: {(cut.FindAll("#sin-permiso").Count == 1 ? "sí" : "no")}; formulario del alta: {(cut.FindAll("#codigo").Count == 1 ? "sí" : "no")}");
        Assert.That(cut.FindAll("#sin-permiso"), Is.Empty);
        Assert.That(cut.FindAll("#codigo"), Has.Count.EqualTo(1));
    }

    [Test]
    public void Sin_sesion_el_enrutador_manda_a_ingresar()
    {
        ctx.AddAuthorization();   // sin SetAuthorized: nadie ingresó

        Ir("tramos/nuevo");

        var destino = ctx.Services.GetRequiredService<NavigationManager>().Uri;
        NUnit.Framework.TestContext.Out.WriteLine($"tramos/nuevo · sin sesión -> {destino}");
        Assert.That(destino, Does.EndWith("/ingreso?ReturnUrl=%2Ftramos%2Fnuevo"));
    }

    private sealed class TokenDePrueba : AntiforgeryStateProvider
    {
        public override AntiforgeryRequestToken? GetAntiforgeryToken() =>
            new("token-de-prueba", "__RequestVerificationToken");
    }
}
