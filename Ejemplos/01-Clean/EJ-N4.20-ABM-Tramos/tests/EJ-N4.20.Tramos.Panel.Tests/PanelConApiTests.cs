using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Api;
using Tramos.Panel.Components.Abm;

namespace Tramos.Panel.Tests;

/// <summary>
/// El ABM contra la API de verdad, por loopback: la API corre aparte, con su base migrada y sembrada con sembrar.sql
/// (los dos tramos del caso, 21 de RN9998 y el bacheo de RN99990020), y su dirección llega en Api__BaseUrl.
/// Sin la variable, quedan ignoradas. Escriben en la base, cada una sobre tramos distintos: se corren una vez.
/// </summary>
[Category("Api")]
[NonParallelizable]
public class PanelConApiTests
{
    private BunitContext ctx = null!;

    [SetUp]
    public void Preparar()
    {
        var direccion = Environment.GetEnvironmentVariable("Api__BaseUrl") ?? "";
        if (direccion == "")
            Assert.Ignore("Sin API: falta la variable Api__BaseUrl.");

        ctx = new BunitContext();
        ctx.Services.AddSingleton(new ClienteDeTramos(new HttpClient { BaseAddress = new Uri(direccion) }));
    }

    [TearDown]
    public void Limpiar() => ctx?.Dispose();

    private static TimeSpan Espera => TimeSpan.FromSeconds(10);

    private IRenderedComponent<AbmDeTramos> Lista(string? page = null, string? q = null, string? orden = null)
    {
        var cut = ctx.Render<AbmDeTramos>(p => p.Add(c => c.Page, page).Add(c => c.Q, q).Add(c => c.Orden, orden));
        cut.Hasta(() => cut.FindAll(".section-label__count"), Has.Count.EqualTo(1), Espera);
        // La espera termina adentro del dibujo de la lista, mientras el renderer todavía cierra esa vuelta. Un clic que
        // llega en ese momento queda en cola, y Click() no espera a que se atienda: el paso siguiente no encontraría
        // el modal. Se espera a que el renderer quede libre.
        cut.InvokeAsync(() => { }).GetAwaiter().GetResult();
        TestContext.Out.WriteLine($"  {cut.Find(".section-label__count").TextContent}: "
            + string.Join(", ", cut.FindAll("tbody tr td:first-child").Select(td => td.TextContent.Trim())));
        return cut;
    }

    [Test]
    public void La_pagina_3_la_corta_la_API_y_el_filtro_lo_aplica_la_API()
    {
        var pagina3 = Lista(page: "3");
        Assert.That(pagina3.FindAll("tbody tr"), Has.Count.EqualTo(3));
        Assert.That(pagina3.Find(".section-label__count").TextContent, Does.Contain("23 tramos · página 3 de 3"));

        var filtrada = Lista(q: "rn9998001");
        Assert.That(filtrada.Find(".section-label__count").TextContent, Does.StartWith("1 tramo ·"));
        Assert.That(filtrada.Find("tbody td").TextContent, Is.EqualTo("RN99980010"));
    }

    [Test]
    public void El_alta_con_una_ruta_que_no_existe_deja_el_mensaje_de_la_API_en_el_codigo()
    {
        var cut = Lista();
        cut.Find("[data-accion=nuevo]").Click();
        cut.Find("#alta-codigo").Change("RN12340010");
        cut.Find("#alta-superficie").Change("Pavimentada");
        cut.Find(".wizard [data-accion=siguiente]").Click();
        cut.Find("#alta-origen").Change("0");
        cut.Find("#alta-destino").Change("5");
        cut.Find(".wizard [data-accion=confirmar]").Click();

        // El mensaje del código está en el paso 1: mientras el asistente siga en el 2, el campo no existe.
        cut.Hasta(() => cut.FindAll("#alta-codigo-error").FirstOrDefault()?.TextContent ?? "", Is.Not.Empty, Espera);
        TestContext.Out.WriteLine($"  Mensaje al lado del código: {cut.Find("#alta-codigo-error").TextContent}");
        Assert.That(cut.Find("#alta-codigo-error").TextContent, Is.EqualTo("La ruta RN1234 no existe."));
        Assert.That(cut.FindAll("[data-acuse]"), Is.Empty);
    }

    [Test]
    public void El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube()
    {
        var cut = Lista();
        cut.Find("[data-accion=nuevo]").Click();
        cut.Find("#alta-codigo").Change(" rn99990040 ");
        cut.Find("#alta-superficie").Change("Pavimentada");
        cut.Find(".wizard [data-accion=siguiente]").Click();
        cut.Find("#alta-origen").Change("20");
        cut.Find("#alta-destino").Change("31.5");
        cut.Find(".wizard [data-accion=confirmar]").Click();

        cut.Hasta(() => cut.FindAll("[data-acuse]"), Has.Count.EqualTo(1), Espera);
        TestContext.Out.WriteLine($"  Acuse: {cut.Find("[data-acuse]").TextContent}; {cut.Find(".section-label__count").TextContent}");
        Assert.That(cut.Find("[data-acuse]").TextContent, Is.EqualTo("Tramo RN99990040 guardado."));
        Assert.That(cut.Find(".section-label__count").TextContent, Does.StartWith("24 tramos"));
    }

    [Test]
    public void La_modificacion_que_rompe_una_regla_queda_en_su_campo_y_la_buena_da_acuse()
    {
        var cut = Lista(q: "RN99990030");
        cut.Find("[data-accion=editar]").Click();
        cut.Find("#edicion-origen").Change("20");
        cut.Find("#edicion-destino").Change("12.5");
        cut.Find("form.modal-form__caja").Submit();

        cut.Hasta(() => cut.Find("#edicion-destino-error").TextContent, Is.Not.Empty, Espera);
        TestContext.Out.WriteLine($"  Mensaje al lado del destino: {cut.Find("#edicion-destino-error").TextContent}");
        Assert.That(cut.Find("#edicion-destino-error").TextContent, Is.EqualTo("La progresiva de destino tiene que ser mayor que la de origen."));

        cut.Find("#edicion-origen").Change("12.5");
        cut.Find("#edicion-destino").Change("20");
        cut.Find("#edicion-superficie").Change("Pavimentada");
        cut.Find("form.modal-form__caja").Submit();

        cut.Hasta(() => cut.FindAll("[data-acuse]"), Has.Count.EqualTo(1), Espera);
        TestContext.Out.WriteLine($"  Acuse: {cut.Find("[data-acuse]").TextContent}");
        Assert.That(cut.Find("tbody tr td:nth-child(2)").TextContent, Is.EqualTo("Pavimentada"), "la lista releída trae el cambio");
    }

    [Test]
    public void La_baja_de_un_tramo_con_bacheos_la_rechaza_la_API_y_la_de_uno_sin_bacheos_da_acuse()
    {
        var cut = Lista(q: "RN99990020");
        cut.Find("[data-accion=mas]").Click();
        cut.Find("[data-accion=baja]").Click();
        cut.Find("[role=dialog] [data-accion=confirmar]").Click();
        cut.Hasta(() => cut.FindAll("[role=alert]"), Has.Count.EqualTo(1), Espera);
        TestContext.Out.WriteLine($"  {cut.Find("[role=alert]").TextContent}");
        Assert.That(cut.Find("[role=alert]").TextContent, Does.Contain("tiene bacheos"));
        Assert.That(cut.FindAll("tbody tr"), Has.Count.EqualTo(1), "sigue en la lista");

        var otra = Lista(q: "RN99980210");
        otra.Find("[data-accion=mas]").Click();
        otra.Find("[data-accion=baja]").Click();
        otra.Find("[role=dialog] [data-accion=confirmar]").Click();
        otra.Hasta(() => otra.FindAll("[data-acuse]"), Has.Count.EqualTo(1), Espera);
        TestContext.Out.WriteLine($"  {otra.Find("[data-acuse]").TextContent}");
        Assert.That(otra.Find("[data-vacio]").GetAttribute("data-vacio"), Is.EqualTo("sin-coincidencias"));
    }
}
