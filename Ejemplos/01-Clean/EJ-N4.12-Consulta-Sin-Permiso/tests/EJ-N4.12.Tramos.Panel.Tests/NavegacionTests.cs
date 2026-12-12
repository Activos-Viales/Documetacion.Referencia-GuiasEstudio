using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Components.Layout;

namespace Tramos.Panel.Tests;

/// <summary>
/// La barra y el menú, dibujados sin navegador (bUnit). Se hace clic, se da foco y se navega,
/// y se mira el HTML que resulta. El JavaScript del tema no corre aquí: se comprueba que se lo llama.
/// </summary>
public class NavegacionTests
{
    private BunitContext ctx = null!;

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        ctx.JSInterop.Setup<string>("tema.actual").SetResult("claro");
        // El formulario de salida lleva su token antifalsificación; aquí lo da un proveedor de prueba.
        ctx.Services.AddSingleton<AntiforgeryStateProvider, TokenDePrueba>();
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<Navegacion> Dibujar(string ruta = "/")
    {
        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo(ruta);
        return ctx.Render<Navegacion>();
    }

    private static bool Oculto(IRenderedComponent<Navegacion> cut, string selector) =>
        cut.Find(selector).HasAttribute("hidden");

    [Test]
    public void El_cajon_abre_con_el_boton_y_cierra_con_el_fondo()
    {
        var cut = Dibujar();
        Assert.That(cut.Find("#menu-lateral").ClassList, Does.Not.Contain("is-open"));
        Assert.That(cut.Find(".topbar__menu").GetAttribute("aria-expanded"), Is.EqualTo("false"));

        cut.Find(".topbar__menu").Click();
        Assert.That(cut.Find("#menu-lateral").ClassList, Does.Contain("is-open"));
        Assert.That(cut.Find(".topbar__menu").GetAttribute("aria-expanded"), Is.EqualTo("true"));

        cut.Find(".sidebar__backdrop").Click();
        Assert.That(cut.Find("#menu-lateral").ClassList, Does.Not.Contain("is-open"));
        Assert.That(cut.FindAll(".sidebar__backdrop"), Is.Empty);
    }

    [Test]
    public void Al_navegar_se_cierra_el_cajon_y_se_abre_el_grupo_de_la_seccion()
    {
        var cut = Dibujar("/tramos");
        Assert.That(Oculto(cut, "#grupo-red-vial"), Is.False);
        Assert.That(Oculto(cut, "#grupo-activos"), Is.True);
        cut.Find(".topbar__menu").Click();

        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo("/bacheos");

        cut.WaitForAssertion(() =>
        {
            Assert.That(cut.Find("#menu-lateral").ClassList, Does.Not.Contain("is-open"));
            Assert.That(Oculto(cut, "#grupo-activos"), Is.False);
            Assert.That(Oculto(cut, "#grupo-red-vial"), Is.True);
            Assert.That(cut.Find("#menu-lateral a.is-active").TextContent.Trim(), Is.EqualTo("Bacheos"));
        });
    }

    [Test]
    public void Los_grupos_son_un_acordeon()
    {
        var cut = Dibujar("/tramos");

        cut.Find("button[aria-controls='grupo-activos']").Click();

        Assert.That(Oculto(cut, "#grupo-activos"), Is.False);
        Assert.That(Oculto(cut, "#grupo-red-vial"), Is.True, "abrir uno cierra el otro");
    }

    [Test]
    public void El_menu_horizontal_abre_por_foco_y_por_clic()
    {
        var cut = Dibujar();
        Assert.That(Oculto(cut, "#menu-secciones"), Is.True);

        cut.Find(".horizontal-nav__trigger").Focus();          // llegar con Tab
        Assert.That(Oculto(cut, "#menu-secciones"), Is.False, "abre por foco");

        cut.Find(".horizontal-nav__trigger").Click();          // el clic del mismo gesto no lo cierra
        Assert.That(Oculto(cut, "#menu-secciones"), Is.False, "el clic que sigue al foco no lo cierra");

        cut.Find(".horizontal-nav__trigger").Click();
        Assert.That(Oculto(cut, "#menu-secciones"), Is.True, "otro clic lo cierra");

        cut.Find(".horizontal-nav__trigger").Click();
        Assert.That(Oculto(cut, "#menu-secciones"), Is.False, "abre por clic");

        cut.Find(".horizontal-nav__item").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.That(Oculto(cut, "#menu-secciones"), Is.True, "Escape lo cierra");
    }

    [Test]
    public void El_menu_de_usuario_abre_por_clic_y_cierra_con_Escape()
    {
        var cut = Dibujar();
        Assert.That(Oculto(cut, "#menu-usuario"), Is.True);

        cut.Find("button.user").Click();
        Assert.That(Oculto(cut, "#menu-usuario"), Is.False);
        Assert.That(cut.Find("button.user").GetAttribute("aria-expanded"), Is.EqualTo("true"));

        cut.Find(".user-menu").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.That(Oculto(cut, "#menu-usuario"), Is.True);
    }

    [Test]
    public void El_boton_de_tema_llama_a_tema_alternar_y_cambia_su_rotulo()
    {
        ctx.JSInterop.Setup<string>("tema.alternar").SetResult("oscuro");
        var cut = Dibujar();
        Assert.That(cut.Find("#tema").TextContent.Trim(), Is.EqualTo("Modo oscuro"));

        cut.Find("button.user").Click();
        cut.Find("#tema").Click();

        ctx.JSInterop.VerifyInvoke("tema.alternar");
        Assert.That(cut.Find("#tema").TextContent.Trim(), Is.EqualTo("Modo claro"));
    }

    [Test]
    public void El_cierre_de_sesion_es_un_formulario_POST_con_su_token()
    {
        var cut = Dibujar();

        var formulario = cut.Find("form[action='cuenta/salida']");
        var cerrar = formulario.QuerySelector("button.user-menu__item--danger")!;

        Assert.That(formulario.GetAttribute("method"), Is.EqualTo("post"));
        Assert.That(formulario.QuerySelector("input[type=hidden][name=__RequestVerificationToken]"), Is.Not.Null);
        Assert.That(cerrar.TextContent.Trim(), Is.EqualTo("Cerrar sesión"));
        Assert.That(cerrar.GetAttribute("type"), Is.EqualTo("submit"));
        Assert.That(cerrar.HasAttribute("disabled"), Is.False);
    }

    [Test]
    public void El_menu_de_usuario_muestra_quien_ingreso()
    {
        ctx.AddAuthorization().SetAuthorized("operador");

        var cut = Dibujar();

        Assert.That(cut.Find(".user-menu__name").TextContent.Trim(), Is.EqualTo("operador"));
        Assert.That(cut.Find(".user .avatar").TextContent.Trim(), Is.EqualTo("OP"));
    }

    [TestCase("consulta", "Consulta", "nivel 1 · Consulta")]
    [TestCase("carga", "Carga", "nivel 2 · Carga")]
    [TestCase("admin", "Administrador", "nivel 4 · Administrador")]
    public void El_menu_de_usuario_muestra_el_nivel(string usuario, string rol, string esperado)
    {
        ctx.AddAuthorization().SetAuthorized(usuario).SetRoles(rol);

        var cut = Dibujar();

        NUnit.Framework.TestContext.Out.WriteLine($"{usuario} ({rol}) -> {cut.Find("#nivel").TextContent.Trim()}");
        Assert.That(cut.Find("#nivel").TextContent.Trim(), Is.EqualTo(esperado));
    }

    private sealed class TokenDePrueba : AntiforgeryStateProvider
    {
        public override AntiforgeryRequestToken? GetAntiforgeryToken() =>
            new("token-de-prueba", "__RequestVerificationToken");
    }
}
