using Bunit;
using TestContext = NUnit.Framework.TestContext;

namespace Consola.Tests;

/// <summary>
/// Las reglas que no son un estado: la consola no inventa contenido ni rutas, lo provisional no queda, el alta la
/// confirma la persona en el panel, y el campo no corta lo tecleado.
/// </summary>
public class ReglasDeLaConsolaTests
{
    private BunitContext ctx = null!;

    [SetUp]
    public void Preparar() => ctx = new BunitContext();

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    [Test]
    public void El_texto_que_trae_una_marca_se_ve_como_texto_y_solo_hay_enlaces_del_catalogo()
    {
        var respondedor = new RespondedorDePrueba
        {
            Responder = _ => new Respuesta(
                "Mirá <a href=\"https://ejemplo.test/robar\">acá</a> o en /admin.", "Respuesta con marca.",
                [
                    new("D-99"),                                                                  // no está en el catálogo
                    new("D-02", new Dictionary<string, string> { ["codigo"] = "../../admin?x=1" }), // un valor no cambia la ruta
                    new("D-02"),                                                                  // le falta el argumento
                ]),
        };
        var (cut, _) = Montaje.Montar(ctx, respondedor);
        cut.Abrir();
        cut.Escribir("¿Qué tramos tiene la RN9999?");
        cut.Esperar(() => cut.FindAll("[data-texto]").Count > 0);
        TestContext.Out.WriteLine("  " + cut.Find("article").OuterHtml);

        Assert.That(cut.Find("[data-texto]").TextContent, Does.Contain("<a href=\"https://ejemplo.test/robar\">"));
        Assert.That(cut.Find("[data-texto]").QuerySelector("a"), Is.Null, "la marca no se vuelve un enlace");
        Assert.That(cut.FindAll("a[data-destino]").Select(a => a.GetAttribute("href")),
            Is.EqualTo(new[] { "tramos?q=..%2F..%2Fadmin%3Fx%3D1" }));
    }

    [Test]
    public void La_redaccion_que_inventa_un_numero_no_queda_y_vuelve_la_respuesta_fija()
    {
        var respondedor = new RespondedorDePrueba
        {
            Responder = _ => new Respuesta("Bacheo: un daño del pavimento registrado sobre un tramo.", "Qué es un bacheo.", [], Redactable: true),
        };
        var redactor = new Redactor(new ChatGuionado(ChatGuionado.GuionDeDemostracion, TimeSpan.FromMilliseconds(20)));
        var (cut, _) = Montaje.Montar(ctx, respondedor, redactor: redactor);
        cut.Abrir();
        cut.Escribir("¿Qué es un bacheo?");
        cut.Esperar(() => cut.FindAll("[data-texto]").Count > 0);
        TestContext.Out.WriteLine("  " + cut.Find("article").OuterHtml);

        Assert.That(cut.Find("[data-texto]").TextContent, Is.EqualTo("Bacheo: un daño del pavimento registrado sobre un tramo."));
        Assert.That(cut.Find("[data-aviso]").TextContent, Is.EqualTo("La redacción no pasó la verificación; esta es la respuesta fija."));
        Assert.That(cut.Find("[data-origen]").TextContent.Trim(), Is.EqualTo("Respuesta fija"));
        Assert.That(cut.Find("article").TextContent, Does.Not.Contain("340"), "nada de lo provisional queda");
    }

    [Test]
    public void La_redaccion_valida_queda_con_el_rotulo_de_la_IA()
    {
        var respondedor = new RespondedorDePrueba
        {
            Responder = _ => new Respuesta("Progresiva: el kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo.",
                "Qué es una progresiva.", [], Redactable: true),
        };
        var redactor = new Redactor(new ChatGuionado(ChatGuionado.GuionDeDemostracion, TimeSpan.FromMilliseconds(20)));
        var (cut, _) = Montaje.Montar(ctx, respondedor, redactor: redactor);
        cut.Abrir();
        Assert.That(cut.Hay("[data-motivo]"), Is.False, "con IA no hay motivo de apagado");
        cut.Escribir("¿Qué es una progresiva?");
        cut.Esperar(() => cut.FindAll("[data-texto]").Count > 0);

        Assert.That(cut.Find("[data-texto]").TextContent, Does.StartWith("Una progresiva es el kilómetro de la ruta"));
        Assert.That(cut.Find("[data-origen]").TextContent.Trim(), Is.EqualTo("Redactado con IA: verificá"));
    }

    [Test]
    public void Revisar_y_registrar_abre_el_alta_del_panel_con_los_datos_que_armo_el_codigo()
    {
        var (cut, conversacion) = Montaje.Montar(ctx, new RespuestasFijas(RespuestasFijas.GuionDeDemostracion(TimeSpan.FromMinutes(1))));
        cut.Abrir();
        cut.FindAll("[aria-label=Sugerencias] button").Single(b => b.TextContent.StartsWith("Cargá")).Click();
        cut.Esperar(() => cut.FindAll("a[data-destino]").Count > 0);
        TestContext.Out.WriteLine("  " + cut.Find("article").OuterHtml);

        var enlace = cut.Find("a[data-destino]");
        Assert.That(enlace.TextContent, Is.EqualTo("Revisar y registrar"));
        Assert.That(enlace.GetAttribute("href"),
            Is.EqualTo("tramos?alta=1&codigo=RN99990040&superficie=NoPavimentada&desde=20&hasta=32"));
        Assert.That(enlace.ClassList, Does.Contain("btn--primario"));
        Assert.That(cut.FindAll("form, button[type=submit]"), Is.Empty, "la consola no tiene con qué guardar");
        Assert.That(cut.Find("[data-texto]").TextContent, Does.Contain("la consola no guarda nada"));
    }

    [Test]
    public void El_campo_no_corta_lo_tecleado_y_dice_cuantos_sobran()
    {
        var opciones = new OpcionesDeLaConsola { MaximoDeCaracteres = 10 };
        var (cut, conversacion) = Montaje.Montar(ctx, new RespondedorDePrueba(), opciones);
        cut.Abrir();
        cut.Find("textarea").Input("doce letras!");

        Assert.That(cut.Find("[data-contador]").TextContent.Trim(), Is.EqualTo("2 de más"));
        Assert.That(cut.Find("button[data-accion=enviar]").GetAttribute("aria-disabled"), Is.EqualTo("true"));
        cut.Find("button[data-accion=enviar]").Click();
        Assert.That(conversacion.Turnos, Is.Empty);
    }

    [Test]
    public void La_consola_es_un_dialogo_no_modal_con_nombre_y_una_region_viva()
    {
        var (cut, _) = Montaje.Montar(ctx, new RespondedorDePrueba());
        var abrir = cut.Find("button[data-accion=abrir]");
        Assert.That(abrir.GetAttribute("aria-expanded"), Is.EqualTo("false"));
        Assert.That(abrir.GetAttribute("aria-controls"), Is.EqualTo("consola"));
        cut.Abrir();

        var consola = cut.Find("section#consola");
        Assert.That(consola.GetAttribute("role"), Is.EqualTo("dialog"));
        Assert.That(consola.GetAttribute("aria-modal"), Is.EqualTo("false"));
        Assert.That(consola.GetAttribute("aria-labelledby"), Is.EqualTo("consola-titulo"));
        Assert.That(cut.FindAll("[role=status][aria-live=polite]"), Has.Count.EqualTo(1));
        Assert.That(cut.Find("label[for=consola-campo]").TextContent, Is.EqualTo("Tu pregunta"));
        Assert.That(cut.Find("button[data-accion=abrir]").GetAttribute("aria-expanded"), Is.EqualTo("true"));

        cut.Find("section#consola").KeyDown(new Microsoft.AspNetCore.Components.Web.KeyboardEventArgs { Key = "Escape" });
        Assert.That(cut.Hay("section#consola"), Is.False, "Escape cierra");
    }

    [Test]
    public void El_chip_dice_la_pantalla_y_se_puede_quitar_y_reponer()
    {
        var respondedor = new RespondedorDePrueba();
        var (cut, _) = Montaje.Montar(ctx, respondedor);
        cut.Abrir();
        Assert.That(cut.Find("[data-chip]").TextContent, Does.Contain("Pantalla: Inicio"));

        cut.Find(".consola__chip-quitar").Click();
        Assert.That(cut.Hay("[data-chip]"), Is.False);
        cut.Escribir("hola");
        Assert.That(respondedor.Consultas.Single().Contexto, Is.Null, "sin chip, la pregunta va sin pantalla");

        cut.Find("[data-chip-reponer]").Click();
        Assert.That(cut.Find("[data-chip]").TextContent, Does.Contain("Inicio"));
    }
}
