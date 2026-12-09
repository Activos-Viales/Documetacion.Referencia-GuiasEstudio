using System.Net;
using AngleSharp.Dom;
using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts;
using Tramos.Panel.Alta;
using Tramos.Panel.Components.Layout;
using Tramos.Panel.Components.Pages;
using Tramos.Panel.Tests.Alta;
using static Tramos.Panel.Tests.Alta.Pantalla;

namespace Tramos.Panel.Tests.Accesibilidad;

/// <summary>
/// Los requisitos A11Y-ALTA-1 (WCAG 2.1.1, teclado) y A11Y-ALTA-2 (WCAG 3.3.1, identificación del error) de
/// ACCESIBILIDAD.md, sin API: la pantalla habla con el manejador falso, como en FlujoDelAltaTests. Cada prueba
/// imprime lo que miró, para que la salida muestre qué se comprobó y no sólo «pasó».
/// </summary>
public class AccesibilidadDelAltaTests
{
    private BunitContext ctx = null!;

    private static readonly TramoResponse TramoNuevo =
        new(Guid.Parse("6f1c2b8e-0000-4000-8000-000000000040"), "RN99990040", "Pavimentada", 20m, 31.5m);

    /// <summary>
    /// La única acción del panel que no está en un control nativo: el fondo oscuro que cierra el menú lateral con un
    /// clic. Con teclado, lo cierra el mismo botón que lo abrió (lo comprueba
    /// El_fondo_que_cierra_el_menu_tiene_su_equivalente_de_teclado).
    /// </summary>
    private static readonly Dictionary<string, string> Excepciones = new()
    {
        [".sidebar__backdrop"] = "el botón «Cerrar menú» (.topbar__menu) hace lo mismo",
    };

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        ctx.JSInterop.Setup<string>("tema.actual").SetResult("claro");
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<AltaDeTramo> Dibujar(Func<HttpRequestMessage, Task<HttpResponseMessage>> responder)
    {
        ctx.Services.AddSingleton(new ClienteDeTramos(new HttpClient(new ManejadorFalso(responder)) { BaseAddress = ManejadorFalso.Base }));
        return ctx.Render<AltaDeTramo>();
    }

    private static void Mirar(string momento, IEnumerable<IElement> elementos)
    {
        var conManejador = elementos
            .Where(e => e.Attributes.Any(a => a.Name.StartsWith("blazor:on", StringComparison.Ordinal)))
            .Select(e => $"<{e.LocalName}{(e.Id is { Length: > 0 } id ? "#" + id : "")}> "
                + string.Join(",", e.Attributes.Where(a => a.Name.StartsWith("blazor:on")).Select(a => a.Name["blazor:".Length..])))
            .ToArray();
        TestContext.Out.WriteLine($"{momento}: {conManejador.Length} elementos con manejador");
        foreach (var c in conManejador) TestContext.Out.WriteLine($"  {c}");
        Assert.That(conManejador, Is.Not.Empty, "la comprobación tiene que ver los manejadores: si no ve ninguno, no prueba nada");
    }

    // ---------- A11Y-ALTA-1 · WCAG 2.1.1 Teclado ----------

    [Test]
    public void A11Y_ALTA_1_el_formulario_vacio_se_usa_solo_con_teclado()
    {
        var cut = Dibujar(ManejadorFalso.Estado(HttpStatusCode.OK));
        Mirar("formulario vacío", cut.FindAll("*"));

        Assert.That(Requisitos.SoloConTeclado(cut.FindAll("*")), Is.Empty);
        Assert.That(Requisitos.CamposConEtiqueta(cut.Find("form")), Is.Empty);
        Assert.That(cut.Find("form").QuerySelector("button[type=submit]"), Is.Not.Null,
            "Guardar es el botón de envío del formulario: se activa con el teclado como cualquier botón");
    }

    [Test]
    public void A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien()
    {
        var conError = Dibujar(ManejadorFalso.Problema(422, "La ruta RN1234 no existe.", new() { ["Codigo"] = ["La ruta RN1234 no existe."] }));
        Cargar(conError, "RN12340010", "Pavimentada", "0", "5");
        Guardar(conError);
        Esperar(conError);
        Mirar("después del 422", conError.FindAll("*"));
        Assert.That(Requisitos.SoloConTeclado(conError.FindAll("*")), Is.Empty);

        ctx.Dispose();
        Preparar();
        var exito = Dibujar(ManejadorFalso.Creado(TramoNuevo));
        Cargar(exito, "RN99990040", "Pavimentada", "20", "31.5");
        Guardar(exito);
        Esperar(exito);
        Mirar("después del 201", exito.FindAll("*"));
        Assert.That(Requisitos.SoloConTeclado(exito.FindAll("*")), Is.Empty);
    }

    [Test]
    public void A11Y_ALTA_1_la_barra_y_el_menu_lateral_se_usan_con_teclado()
    {
        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo("/tramos/nuevo");
        var nav = ctx.Render<Navegacion>();
        nav.Find(".topbar__menu").Click();   // con el cajón abierto aparece el fondo
        Mirar("barra y menú, con el cajón abierto", nav.FindAll("*"));

        Assert.That(Requisitos.SoloConTeclado(nav.FindAll("*"), Excepciones), Is.Empty);
    }

    [Test]
    public void El_fondo_que_cierra_el_menu_tiene_su_equivalente_de_teclado()
    {
        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo("/tramos/nuevo");
        var nav = ctx.Render<Navegacion>();

        nav.Find(".topbar__menu").Click();
        Assert.That(nav.Find("#menu-lateral").ClassList, Does.Contain("is-open"));
        Assert.That(nav.Find(".topbar__menu").GetAttribute("aria-label"), Is.EqualTo("Cerrar menú"));

        nav.Find(".topbar__menu").Click();   // el mismo botón, que el teclado alcanza
        Assert.That(nav.Find("#menu-lateral").ClassList, Does.Not.Contain("is-open"));
        Assert.That(nav.FindAll(".sidebar__backdrop"), Is.Empty);
        TestContext.Out.WriteLine("el botón del menú abre y cierra el cajón: el fondo no es la única forma de cerrarlo");
    }

    // ---------- A11Y-ALTA-2 · WCAG 3.3.1 Identificación del error ----------

    [TestCase("Codigo", "codigo", "La ruta RN1234 no existe.")]
    [TestCase("Codigo", "codigo", "Ya existe un tramo con el código RN99990040.")]
    [TestCase("ProgresivaOrigenKm", "origen", "La progresiva de origen no puede pasar de 999999.999 km.")]
    [TestCase("ProgresivaDestinoKm", "destino", "La progresiva de destino tiene que ser mayor que la de origen.")]
    public void A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto(string campo, string id, string regla)
    {
        var cut = Dibujar(ManejadorFalso.Problema(422, regla, new() { [campo] = [regla] }));
        Assert.That(cut.FindAll("[aria-invalid=true]"), Is.Empty, "antes de guardar, ningún campo marcado");

        Cargar(cut, "RN12340010", "Pavimentada", "20", "31.5");
        Guardar(cut);
        Esperar(cut);

        var raiz = cut.Find("div.alta");
        var faltas = Requisitos.ErrorIdentificadoYDescrito(raiz, id, regla, out var leido);
        faltas.AddRange(Requisitos.SoloLosCamposConError(raiz, id));
        TestContext.Out.WriteLine($"422 en {campo}: #{id} aria-invalid=\"{cut.Find($"#{id}").GetAttribute("aria-invalid")}\", "
            + $"aria-describedby=\"{cut.Find($"#{id}").GetAttribute("aria-describedby")}\" -> «{leido}»");
        TestContext.Out.WriteLine($"  aviso (role=alert): {cut.Find("[role=alert]").TextContent.Trim()}");

        Assert.That(faltas, Is.Empty);
        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.EqualTo(TextosDelAlta.ResumenDeEntrada));
    }

    [Test]
    public void A11Y_ALTA_2_un_400_por_la_superficie_identifica_la_lista_con_el_texto_del_panel()
    {
        var cut = Dibujar(ManejadorFalso.Problema(400, null, new() { ["Superficie"] = ["The Superficie field is required."] }));
        Cargar(cut, "RN99990040", "", "20", "31.5");
        Guardar(cut);
        Esperar(cut);

        var raiz = cut.Find("div.alta");
        var faltas = Requisitos.ErrorIdentificadoYDescrito(raiz, "superficie", TextosDelAlta.FaltaElDato("Superficie"), out var leido);
        faltas.AddRange(Requisitos.SoloLosCamposConError(raiz, "superficie"));
        TestContext.Out.WriteLine($"400 en Superficie: #superficie aria-invalid=\"{cut.Find("#superficie").GetAttribute("aria-invalid")}\" -> «{leido}»");
        TestContext.Out.WriteLine($"  aviso (role=alert): {cut.Find("[role=alert]").TextContent.Trim()}");

        Assert.That(faltas, Is.Empty);
        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.EqualTo(TextosDelAlta.ResumenDeEntrada));
    }

    [Test]
    public void A11Y_ALTA_2_al_corregir_el_campo_deja_de_estar_marcado()
    {
        var regla = "La ruta RN1234 no existe.";
        var cut = Dibujar(ManejadorFalso.Problema(422, regla, new() { ["Codigo"] = [regla] }));
        Cargar(cut, "RN12340010", "Pavimentada", "0", "5");
        Guardar(cut);
        Esperar(cut);
        Assert.That(cut.Find("#codigo").GetAttribute("aria-invalid"), Is.EqualTo("true"));

        cut.Find("#codigo").Change("RN99990010");
        TestContext.Out.WriteLine($"después de corregir: aria-invalid=\"{cut.Find("#codigo").GetAttribute("aria-invalid")}\", "
            + $"#codigo-error «{cut.Find("#codigo-error").TextContent.Trim()}»");
        Assert.That(cut.Find("#codigo").GetAttribute("aria-invalid"), Is.Not.EqualTo("true"));
        Assert.That(cut.Find("#codigo-error").TextContent.Trim(), Is.Empty, "el mensaje ya no describe lo que hay");
    }
}
