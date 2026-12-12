using Bunit;
using TestContext = NUnit.Framework.TestContext;

namespace Consola.Tests;

/// <summary>
/// Una prueba de componente por estado de la tabla de T-N12.9.2: lo que se ve, lo que se anuncia y lo que no puede
/// pasar. La consola se dibuja sin navegador (bUnit) y sin modelo: las respuestas las da un doble o el guion.
/// </summary>
public class EstadosDeLaConsolaTests
{
    private BunitContext ctx = null!;

    [SetUp]
    public void Preparar() => ctx = new BunitContext();

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private static void Mostrar(IRenderedComponent<ConsolaConversacional> cut, string selector = "section.consola")
    {
        foreach (var e in cut.FindAll(selector))
            TestContext.Out.WriteLine("  " + e.OuterHtml.Replace("\n", " "));
    }

    [Test]
    public void E01_Vacio_dice_que_sabe_contestar_y_ofrece_sugerencias_como_tarjetas()
    {
        var (cut, _) = Montaje.Montar(ctx, new RespondedorDePrueba());
        cut.Abrir();
        Mostrar(cut, "[data-vacio]");

        Assert.That(cut.Estado(), Is.EqualTo("Vacio"));
        Assert.That(cut.Find("[data-vacio] .consola__vacio-titulo").TextContent, Does.Contain("¿Qué querés saber"));
        Assert.That(cut.FindAll("[role=group][aria-label=Sugerencias] button"), Has.Count.EqualTo(3));
        Assert.That(cut.Hay("[aria-label='Probá con']"), Is.False, "las sugerencias no se repiten sobre el compositor");
        Assert.That(cut.Find("button[data-accion=enviar]").GetAttribute("aria-disabled"), Is.EqualTo("true"), "campo vacío");
    }

    [Test]
    public void E02_Pensando_vacia_el_campo_no_deja_mandar_otra_y_avisa_la_demora()
    {
        var respondedor = new RespondedorDePrueba();
        var (cut, _) = Montaje.Montar(ctx, respondedor);
        cut.Abrir();
        cut.Escribir("¿Qué tramos tiene la RN9999?");
        cut.Esperar(() => cut.Estado() == "Pensando");
        Mostrar(cut, "article");

        Assert.That(cut.Find("[data-buscando]").TextContent, Is.EqualTo("Buscando…"));
        Assert.That(cut.Find("textarea").GetAttribute("value") ?? "", Is.Empty, "el campo se vacía antes de esperar");
        Assert.That(cut.Find(".consola__compositor").GetAttribute("aria-busy"), Is.EqualTo("true"));
        Assert.That(cut.Find("article").GetAttribute("aria-busy"), Is.EqualTo("true"));

        cut.Find("textarea").Input("otra pregunta");
        Assert.That(cut.Find("button[data-accion=enviar]").GetAttribute("aria-disabled"), Is.EqualTo("true"), "no hay cola");
        cut.Find("button[data-accion=enviar]").Click();
        Assert.That(respondedor.Consultas, Has.Count.EqualTo(1));

        cut.Esperar(() => cut.Find("[data-buscando]").TextContent == "Sigue buscando…");
        Assert.That(cut.Find("[data-anuncio]").TextContent, Is.EqualTo("Sigue buscando…"));
    }

    [Test]
    public void E03_Redactando_muestra_el_borrador_oculto_al_lector_y_al_detener_queda_la_respuesta_fija()
    {
        var respondedor = new RespondedorDePrueba
        {
            Responder = _ => new Respuesta("Progresiva: el kilómetro de la ruta donde empieza o termina un tramo.",
                "Qué es una progresiva.", [], Redactable: true),
        };
        var redactor = new Redactor(new ChatGuionado(ChatGuionado.GuionDeDemostracion, TimeSpan.FromMilliseconds(400)));
        var (cut, _) = Montaje.Montar(ctx, respondedor, redactor: redactor);
        cut.Abrir();
        cut.Escribir("¿Qué es una progresiva?");

        cut.Esperar(() => cut.Hay("[data-borrador]") && cut.Find("[data-borrador]").TextContent.Contains("progresiva"));
        Mostrar(cut, "article");
        Assert.That(cut.Estado(), Is.EqualTo("Redactando"));
        var borrador = cut.Find("[data-borrador]");
        Assert.That(borrador.GetAttribute("aria-hidden"), Is.EqualTo("true"), "lo provisional no se anuncia");
        Assert.That(borrador.TextContent, Does.Contain("Borrador, sin verificar"));
        var hijos = cut.Find("article").Children.Select(c => c.GetAttribute("data-accion") ?? c.LocalName).ToList();
        Assert.That(hijos.IndexOf("detener"), Is.LessThan(hijos.IndexOf("p", 1)), "Detener va arriba del texto");

        cut.Find("button[data-accion=detener]").Click();
        cut.Esperar(() => !cut.Hay("[data-borrador]"));
        Mostrar(cut, "article");
        Assert.That(cut.Find("[data-texto]").TextContent, Is.EqualTo("Progresiva: el kilómetro de la ruta donde empieza o termina un tramo."));
        Assert.That(cut.Find("[data-aviso]").TextContent, Is.EqualTo("Detuviste la redacción; esta es la respuesta fija."));
        Assert.That(cut.Find("[data-origen]").TextContent.Trim(), Is.EqualTo("Respuesta fija"));
    }

    [Test]
    public void E04_Respuesta_lleva_rotulo_de_origen_enlaces_del_catalogo_y_anuncia_solo_el_resumen()
    {
        var (cut, _) = Montaje.Montar(ctx, new RespuestasFijas(RespuestasFijas.GuionDeDemostracion(TimeSpan.FromMinutes(1))));
        cut.Abrir();
        cut.Find("[aria-label=Sugerencias] button").Click();
        cut.Esperar(() => cut.Hay("[data-texto]"));
        Mostrar(cut, "article");

        Assert.That(cut.Estado(), Is.EqualTo("Respuesta"));
        Assert.That(cut.Find("[data-texto]").TextContent, Does.StartWith("La ruta RN9999 tiene 2 tramos"));
        Assert.That(cut.Find("[data-origen]").TextContent.Trim(), Is.EqualTo("Respuesta fija"));
        Assert.That(cut.Find("a[data-destino]").GetAttribute("href"), Is.EqualTo("tramos?q=RN9999"));
        Assert.That(cut.Find("a[data-destino]").TextContent, Is.EqualTo("Ver los tramos de RN9999"));
        Assert.That(cut.Find("[data-anuncio]").TextContent, Is.EqualTo("RN9999 tiene 2 tramos."), "un resumen, no el texto entero");
        Assert.That(cut.Find("article").GetAttribute("aria-busy"), Is.EqualTo("false"));
        Assert.That(cut.Hay("[aria-label='Probá con']"), Is.True, "después del primer turno, las sugerencias van como píldoras");
    }

    [Test]
    public void E05_Error_repone_lo_escrito_y_no_ofrece_destino_ni_rotulo()
    {
        var (cut, _) = Montaje.Montar(ctx, new RespondedorDePrueba { Fallar = new HttpRequestException("caído") });
        cut.Abrir();
        cut.Escribir("¿Qué tramos tiene la RN9999?");
        cut.Esperar(() => cut.Estado() == "Error");
        Mostrar(cut, "article");

        Assert.That(cut.Find("[data-texto]").TextContent, Is.EqualTo("No pudimos responder ahora. Tu texto quedó en el campo."));
        Assert.That(cut.Find("textarea").GetAttribute("value"), Is.EqualTo("¿Qué tramos tiene la RN9999?"));
        Assert.That(cut.Hay("[data-destino]"), Is.False);
        Assert.That(cut.Hay("[data-origen]"), Is.False);
        Assert.That(cut.Find("[data-anuncio]").TextContent, Is.EqualTo("No pudimos responder ahora. Tu texto quedó en el campo."));
    }

    [Test]
    public void E05b_Error_por_corte_de_espera()
    {
        var opciones = new OpcionesDeLaConsola
        {
            AvisoDeDemora = TimeSpan.FromMilliseconds(100), EsperaMaxima = TimeSpan.FromMilliseconds(600),
        };
        var (cut, _) = Montaje.Montar(ctx, new RespondedorDePrueba(), opciones);
        cut.Abrir();
        cut.Escribir("¿Cuántos bacheos hay en toda la provincia?");
        cut.Esperar(() => cut.Estado() == "Error");
        // El texto vuelve al campo un render después del error: la consulta terminó en otro hilo (el corte de espera).
        cut.Esperar(() => (cut.Find("textarea").GetAttribute("value") ?? "") != "");

        Assert.That(cut.Find("[data-texto]").TextContent, Is.EqualTo("No pudimos responder ahora. Tu texto quedó en el campo."));
        Assert.That(cut.Find("textarea").GetAttribute("value"), Is.EqualTo("¿Cuántos bacheos hay en toda la provincia?"));
    }

    [Test]
    public void E06_Sin_permiso_da_la_negativa_util_y_no_arma_el_alta()
    {
        var opciones = new OpcionesDeLaConsola { Rol = "consulta" };
        var (cut, _) = Montaje.Montar(ctx, new RespuestasFijas(RespuestasFijas.GuionDeDemostracion(TimeSpan.FromMinutes(1))), opciones);
        cut.Abrir();
        Assert.That(cut.FindAll("[aria-label=Sugerencias] button").Select(b => b.TextContent),
            Has.None.StartsWith("Cargá"), "la sugerencia del alta es del rol de carga");
        cut.Escribir("Cargá el tramo RN99990040, no pavimentado, del km 20 al 32");
        cut.Esperar(() => cut.Hay("[data-bloqueo]"));
        Mostrar(cut, "article");

        Assert.That(cut.Estado(), Is.EqualTo("SinPermiso"));
        Assert.That(cut.Find("[data-bloqueo]").TextContent, Does.StartWith("Tu cuenta es de consulta"));
        Assert.That(cut.Hay("[data-destino]"), Is.False);
    }

    [Test]
    public void E07_Aclaracion_ofrece_rotulos_humanos_y_la_burbuja_muestra_la_eleccion()
    {
        var (cut, _) = Montaje.Montar(ctx, new RespuestasFijas(RespuestasFijas.GuionDeDemostracion(TimeSpan.FromMinutes(1))));
        cut.Abrir();
        cut.Escribir("¿Cómo está el bache?");
        cut.Esperar(() => cut.Hay("[data-opcion]"));
        Mostrar(cut, "article");

        Assert.That(cut.Estado(), Is.EqualTo("Aclaracion"));
        Assert.That(cut.Find("[role=group][aria-label='Opciones para aclarar']"), Is.Not.Null);
        Assert.That(cut.FindAll("[data-opcion]").Select(o => o.TextContent), Is.EqualTo(new[] { "RN99990020, km 3,2", "RN99990020, km 8" }));
        Assert.That(cut.Find("[data-anuncio]").TextContent, Is.EqualTo("Elegí una opción."));

        cut.Find("[data-opcion]").Click();
        cut.Esperar(() => cut.FindAll("article").Count == 2 && cut.FindAll("article")[1].QuerySelector("[data-texto]") is not null);
        Assert.That(cut.FindAll(".consola__pregunta")[1].TextContent, Is.EqualTo("RN99990020, km 3,2"));
        Assert.That(cut.FindAll("[data-texto]")[1].TextContent, Does.Contain("pendiente de reparar"));
    }

    [Test]
    public void E08_IA_apagada_dice_el_motivo_y_sigue_con_respuestas_fijas_sin_controles_muertos()
    {
        var (cut, _) = Montaje.Montar(ctx, new RespuestasFijas(RespuestasFijas.GuionDeDemostracion(TimeSpan.FromMinutes(1))));
        cut.Abrir();
        Mostrar(cut, "header");
        Assert.That(cut.Find("section.consola").GetAttribute("data-ia"), Is.EqualTo("apagada"));
        Assert.That(cut.Find("[data-motivo]").TextContent,
            Is.EqualTo("Redacción con IA apagada: no hay un modelo configurado. Las respuestas son fijas."));

        cut.Escribir("¿Qué es una progresiva?");
        cut.Esperar(() => cut.Hay("[data-texto]"));
        Assert.That(cut.Find("[data-origen]").TextContent.Trim(), Is.EqualTo("Respuesta fija"));
        Assert.That(cut.Hay("[data-accion=detener]"), Is.False);
        Assert.That(cut.Hay("[data-borrador]"), Is.False);
    }

    [Test]
    public void E09_Consola_apagada_no_deja_rastro()
    {
        var (cut, _) = Montaje.Montar(ctx, new RespondedorDePrueba(), new OpcionesDeLaConsola { Encendida = false });
        TestContext.Out.WriteLine($"  markup: «{cut.Markup}»");

        Assert.That(cut.Markup.Trim(), Is.Empty, "ni botón ni panel");
    }

    [Test]
    public void E10_Conversacion_no_disponible_lo_dice_y_ofrece_empezar_una_nueva()
    {
        var (cut, conversacion) = Montaje.Montar(ctx, new RespuestasFijas(RespuestasFijas.GuionDeDemostracion(TimeSpan.FromMinutes(1))));
        var id = conversacion.Id;
        cut.Abrir();
        cut.Escribir("Retomá la conversación de ayer");
        cut.Esperar(() => cut.Hay("[data-no-disponible]"));
        Mostrar(cut, "[data-no-disponible]");

        Assert.That(cut.Estado(), Is.EqualTo("NoDisponible"));
        Assert.That(cut.Find("[data-no-disponible] p").TextContent, Is.EqualTo("Esta conversación ya no está disponible."));
        Assert.That(cut.Find("[data-anuncio]").TextContent, Is.EqualTo("Esta conversación ya no está disponible."));

        cut.Find("button[data-accion=empezar]").Click();
        Assert.That(cut.Estado(), Is.EqualTo("Vacio"));
        Assert.That(conversacion.Id, Is.Not.EqualTo(id), "otra conversación, otro id");
    }
}
