using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Api;
using Tramos.Panel.Components.Abm;

namespace Tramos.Panel.Tests;

/// <summary>
/// El ABM de tramos, dibujado sin navegador (bUnit) contra una API de mentira con estado. Lo que se mira: que la lista
/// sea la página que pidió la dirección (y no un filtro en memoria), los dos vacíos, que el acuse aparezca sólo cuando el
/// servidor dijo que sí, que el rechazo quede en el modal al lado de su campo con lo escrito intacto, y que la baja pase
/// por una guarda que nombra el tramo.
/// </summary>
public class AbmDeTramosTests
{
    private BunitContext ctx = null!;
    private ApiDeTramosFalsa api = null!;

    [SetUp]
    public void Preparar() => ctx = new BunitContext();

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<AbmDeTramos> Dibujar(
        int cuantos = 2, string? page = null, string? size = null, string? q = null, string? orden = null)
    {
        api = new ApiDeTramosFalsa(cuantos);
        ctx.Services.AddSingleton(new ClienteDeTramos(api.Handler.Cliente()));
        return ctx.Render<AbmDeTramos>(p => p
            .Add(c => c.Page, page).Add(c => c.Size, size).Add(c => c.Q, q).Add(c => c.Orden, orden));
    }

    private void Imprimir()
    {
        foreach (var p in api.Handler.Pedidos) TestContext.Out.WriteLine($"  el panel pidió: {p}");
    }

    private static string[] Codigos(IRenderedComponent<AbmDeTramos> cut) =>
        cut.FindAll("table.dtable tbody tr td:first-child").Select(td => td.TextContent.Trim()).ToArray();

    [Test]
    public void La_pagina_3_ordenada_es_la_que_pide_la_direccion_y_el_paginador_son_enlaces()
    {
        var cut = Dibujar(cuantos: 23, page: "3", size: "10", orden: "-codigo");
        Imprimir();
        TestContext.Out.WriteLine("  filas: " + string.Join(", ", Codigos(cut)));
        TestContext.Out.WriteLine("  " + cut.Find("nav.pager").OuterHtml);

        Assert.That(api.Handler.Pedidos.Single(), Is.EqualTo("GET /api/tramos/pagina?page=3&size=10&orden=-codigo"));
        Assert.That(Codigos(cut), Has.Length.EqualTo(3));
        Assert.That(cut.Find(".section-label__count").TextContent, Does.Contain("23 tramos · página 3 de 3"));
        Assert.That(cut.Find("nav.pager [aria-current=page]").TextContent, Is.EqualTo("3"));
        Assert.That(cut.FindAll("nav.pager a").Select(a => a.GetAttribute("href")),
            Is.EqualTo(new[] { "tramos?page=2&size=10&orden=-codigo", "tramos?page=1&size=10&orden=-codigo", "tramos?page=2&size=10&orden=-codigo" }));
        Assert.That(cut.FindAll("nav.pager button"), Is.Empty, "el paginador no usa eventos");
        Assert.That(cut.Find("th[aria-sort]").GetAttribute("aria-sort"), Is.EqualTo("descending"));
        Assert.That(cut.Find("th[aria-sort] a").GetAttribute("href"), Is.EqualTo("tramos?page=1&size=10&orden=codigo"), "cambiar el orden vuelve a la página 1");
    }

    [Test]
    public void Los_valores_que_no_sirven_vuelven_a_los_de_omision_antes_de_pedir()
    {
        Dibujar(page: "abc", size: "7", orden: "nombre");
        Imprimir();

        Assert.That(api.Handler.Pedidos.Single(), Is.EqualTo("GET /api/tramos/pagina?page=1&size=10&orden=codigo"));
    }

    [Test]
    public void Los_dos_vacios_no_son_el_mismo_estado()
    {
        Dibujar();
        api.Tramos.Clear();
        var sinDatos = ctx.Render<AbmDeTramos>();
        TestContext.Out.WriteLine("  " + sinDatos.Find("[data-vacio]").OuterHtml);
        Assert.That(sinDatos.Find("[data-vacio]").GetAttribute("data-vacio"), Is.EqualTo("sin-datos"));

        api.Tramos.Add(new(Guid.NewGuid(), "RN99990020", "Pavimentada", 0m, 12.5m));
        var sinCoincidencias = ctx.Render<AbmDeTramos>(p => p.Add(c => c.Q, "ZZ"));
        TestContext.Out.WriteLine("  " + sinCoincidencias.Find("[data-vacio]").OuterHtml);
        Assert.That(sinCoincidencias.Find("[data-vacio]").GetAttribute("data-vacio"), Is.EqualTo("sin-coincidencias"));
        Assert.That(sinCoincidencias.Find("[data-vacio] a").GetAttribute("href"), Is.EqualTo("tramos?page=1&size=10&orden=codigo"));
    }

    [Test]
    public void La_fila_ver_y_editar_con_iconos_y_la_baja_aparte_en_el_menu()
    {
        var cut = Dibujar();
        var acciones = cut.FindAll("tbody tr")[0].QuerySelectorAll("[data-accion]").Select(e => $"{e.LocalName}:{e.GetAttribute("data-accion")}").ToArray();
        TestContext.Out.WriteLine("  acciones de la fila: " + string.Join(", ", acciones));

        Assert.That(acciones, Is.EqualTo(new[] { "a:ver", "button:editar", "button:mas", "button:baja" }));
        Assert.That(cut.FindAll("tbody tr")[0].QuerySelector(".row-menu__panel")!.HasAttribute("hidden"), "la baja no está a la vista");
        Assert.That(cut.FindAll("tbody tr")[0].QuerySelector("[data-accion=ver]")!.GetAttribute("aria-label"), Is.EqualTo("Ver el tramo RN99990020"));
    }

    private IRenderedComponent<AbmDeTramos> AltaHastaElPaso2(string codigo, string superficie, string origen, string destino)
    {
        var cut = Dibujar();
        cut.Find("[data-accion=nuevo]").Click();
        cut.Find("#alta-codigo").Change(codigo);
        cut.Find("#alta-superficie").Change(superficie);
        cut.Find(".wizard [data-accion=siguiente]").Click();
        cut.Find("#alta-origen").Change(origen);
        cut.Find("#alta-destino").Change(destino);
        return cut;
    }

    [Test]
    public void Un_422_del_alta_queda_en_el_modal_al_lado_de_su_campo_y_sin_acuse()
    {
        var cut = AltaHastaElPaso2("RN99990040", "Pavimentada", "31.5", "20");
        api.Rechazar = ApiDeTramosFalsa.Rechazo422("La progresiva de destino tiene que ser mayor que la de origen.", "progresivaDestinoKm");

        cut.Find(".wizard [data-accion=confirmar]").Click();

        cut.Hasta(() => cut.Find("#alta-destino-error").TextContent, Is.Not.Empty);
        Imprimir();
        TestContext.Out.WriteLine("  " + cut.Find("#alta-destino").ParentElement!.OuterHtml);
        Assert.That(cut.Find("#alta-destino-error").TextContent, Is.EqualTo("La progresiva de destino tiene que ser mayor que la de origen."));
        Assert.That(cut.Find("#alta-destino").GetAttribute("aria-invalid"), Is.EqualTo("true"));
        Assert.That(cut.Find("#alta-destino").GetAttribute("value"), Is.EqualTo("20"), "lo escrito queda");
        Assert.That(cut.Find("#alta-origen").GetAttribute("value"), Is.EqualTo("31.5"));
        Assert.That(cut.FindAll("[data-modal=alta]"), Has.Count.EqualTo(1), "el modal sigue abierto");
        Assert.That(cut.FindAll("[data-acuse]"), Is.Empty, "sin acuse");
        Assert.That(cut.Find(".contenido > [role=status]").TextContent.Trim(), Is.Empty, "la región viva está, vacía");
        Assert.That(cut.FindAll("[role=alert]"), Is.Empty, "no es un error genérico");
    }

    [Test]
    public void Un_422_del_codigo_vuelve_al_paso_1_con_el_mensaje_en_el_codigo()
    {
        var cut = AltaHastaElPaso2("RN12340010", "Pavimentada", "0", "5");
        api.Rechazar = ApiDeTramosFalsa.Rechazo422("La ruta RN1234 no existe.", "codigo");

        cut.Find(".wizard [data-accion=confirmar]").Click();

        cut.Hasta(() => cut.Find(".wizard__contador").TextContent, Is.EqualTo("Paso 1 de 2"));
        Assert.That(cut.Find("#alta-codigo-error").TextContent, Is.EqualTo("La ruta RN1234 no existe."));
        Assert.That(cut.Find("#alta-codigo").GetAttribute("value"), Is.EqualTo("RN12340010"));
    }

    [Test]
    public void Con_201_hay_acuse_con_el_codigo_que_guardo_el_servidor_y_la_lista_se_vuelve_a_leer()
    {
        var cut = AltaHastaElPaso2("rn99990040", "Pavimentada", "20", "31.5");

        cut.Find(".wizard [data-accion=confirmar]").Click();

        cut.Hasta(() => cut.FindAll("[data-acuse]"), Has.Count.EqualTo(1));
        Imprimir();
        Assert.That(cut.Find("[data-acuse]").TextContent, Is.EqualTo("Tramo RN99990040 guardado."));
        Assert.That(cut.FindAll("[data-modal]"), Is.Empty, "el modal se cerró");
        Assert.That(api.Handler.Pedidos.Count(p => p.StartsWith("GET /api/tramos/pagina")), Is.EqualTo(2), "la lista se leyó otra vez");
        Assert.That(Codigos(cut), Does.Contain("RN99990040"));
    }

    [Test]
    public void Sin_codigo_el_asistente_no_avanza_y_no_se_llama_a_la_API()
    {
        var cut = Dibujar();
        cut.Find("[data-accion=nuevo]").Click();

        cut.Find(".wizard [data-accion=siguiente]").Click();

        Assert.That(cut.Find(".wizard__contador").TextContent, Is.EqualTo("Paso 1 de 2"));
        Assert.That(cut.Find("#alta-codigo-error").TextContent, Is.EqualTo("Escriba el código del tramo."));
        Assert.That(api.Handler.Pedidos.Count(p => !p.StartsWith("GET")), Is.Zero);
    }

    [Test]
    public void Mientras_el_alta_corre_el_boton_queda_deshabilitado_con_su_rotulo()
    {
        var cut = AltaHastaElPaso2("RN99990040", "Pavimentada", "20", "31.5");
        var respuesta = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        api.Esperar = respuesta.Task;   // la API tarda: responde cuando la prueba lo dice

        cut.Find(".wizard [data-accion=confirmar]").Click();

        var boton = cut.Find(".wizard [data-accion=confirmar]");
        TestContext.Out.WriteLine("  " + boton.OuterHtml);
        Assert.That(boton.HasAttribute("disabled"));
        Assert.That(boton.GetAttribute("aria-busy"), Is.EqualTo("true"));
        Assert.That(boton.TextContent.Trim(), Is.EqualTo("Dando de alta…"));
        Assert.That(cut.Find("[data-modal=alta] [data-accion=cerrar]").HasAttribute("disabled"), "tampoco se puede cancelar a mitad");

        respuesta.SetResult();
        cut.Hasta(() => cut.FindAll("[data-acuse]"), Has.Count.EqualTo(1));
    }

    [Test]
    public void La_modificacion_manda_lo_corregido_y_con_204_da_acuse()
    {
        var cut = Dibujar();
        cut.FindAll("[data-accion=editar]")[1].Click();
        Assert.That(cut.Find("#edicion-titulo").TextContent, Is.EqualTo("Editar el tramo RN99990030"));
        Assert.That(cut.Find("#edicion-superficie").GetAttribute("value"), Is.EqualTo("NoPavimentada"), "parte de lo que hay");

        cut.Find("#edicion-superficie").Change("Pavimentada");
        cut.Find("form.modal-form__caja").Submit();

        cut.Hasta(() => cut.FindAll("[data-acuse]"), Has.Count.EqualTo(1));
        Imprimir();
        Assert.That(cut.Find("[data-acuse]").TextContent, Is.EqualTo("Tramo RN99990030 actualizado."));
        Assert.That(api.Handler.Pedidos, Has.One.StartsWith("PUT /api/tramos/8f1c2a3e-0000-4000-8000-000000000030"));
        Assert.That(api.Tramos.Single(t => t.Codigo == "RN99990030").Superficie, Is.EqualTo("Pavimentada"));
    }

    [Test]
    public void La_baja_pasa_por_una_guarda_que_nombra_el_tramo_y_cancelar_no_borra()
    {
        var cut = Dibujar();
        cut.FindAll("[data-accion=mas]")[1].Click();
        cut.FindAll("[data-accion=baja]")[1].Click();

        TestContext.Out.WriteLine("  " + cut.Find("[role=dialog]").OuterHtml);
        Assert.That(cut.Find("#dialogo-titulo").TextContent, Is.EqualTo("¿Dar de baja el tramo RN99990030?"));
        Assert.That(cut.Find("[role=dialog] [data-accion=confirmar]").TextContent, Is.EqualTo("Dar de baja"));

        cut.Find("[role=dialog] [data-accion=cancelar]").Click();

        Assert.That(api.Handler.Pedidos.Count(p => p.StartsWith("DELETE")), Is.Zero);
        Assert.That(api.Tramos, Has.Count.EqualTo(2));
    }

    [Test]
    public void La_baja_confirmada_con_204_da_acuse_y_la_lista_ya_no_la_trae()
    {
        var cut = Dibujar();
        cut.FindAll("[data-accion=mas]")[1].Click();
        cut.FindAll("[data-accion=baja]")[1].Click();
        cut.Find("[role=dialog] [data-accion=confirmar]").Click();

        cut.Hasta(() => cut.FindAll("[data-acuse]"), Has.Count.EqualTo(1));
        Imprimir();
        Assert.That(cut.Find("[data-acuse]").TextContent, Is.EqualTo("Tramo RN99990030 dado de baja."));
        Assert.That(Codigos(cut), Is.EqualTo(new[] { "RN99990020" }));
    }

    [Test]
    public void La_baja_que_el_servidor_rechaza_no_da_acuse_y_dice_por_que()
    {
        var cut = Dibujar();
        api.Rechazar = ApiDeTramosFalsa.Rechazo422("El tramo RN99990020 tiene bacheos: no se puede dar de baja.");
        cut.FindAll("[data-accion=mas]")[0].Click();
        cut.FindAll("[data-accion=baja]")[0].Click();
        cut.Find("[role=dialog] [data-accion=confirmar]").Click();

        cut.Hasta(() => cut.FindAll("[role=alert]"), Has.Count.EqualTo(1));
        Imprimir();
        Assert.That(cut.Find("[role=alert]").TextContent,
            Is.EqualTo("No se dio de baja: El tramo RN99990020 tiene bacheos: no se puede dar de baja."));
        Assert.That(cut.FindAll("[data-acuse]"), Is.Empty);
        Assert.That(Codigos(cut), Has.Length.EqualTo(2));
    }
}
