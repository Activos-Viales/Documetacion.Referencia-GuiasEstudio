using System.Net;
using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts;
using Tramos.Panel.Alta;
using Tramos.Panel.Components.Pages;
using static Tramos.Panel.Tests.Alta.Pantalla;

namespace Tramos.Panel.Tests.Alta;

/// <summary>
/// El flujo del alta, estado por estado, sin API: la pantalla se dibuja con bUnit y su HttpClient habla con un
/// manejador falso que contesta lo que cada prueba necesita. Cada prueba es una rama del flujo (FLU-ALTA-TRAMO.md)
/// y mira la fila de la tabla de estados: qué se ve, qué se puede hacer y qué texto aparece.
/// </summary>
public class FlujoDelAltaTests
{
    private BunitContext ctx = null!;
    private ManejadorFalso manejador = null!;

    private static readonly TramoResponse TramoNuevo =
        new(Guid.Parse("6f1c2b8e-0000-4000-8000-000000000040"), "RN99990040", "Pavimentada", 20m, 31.5m);

    [SetUp]
    public void Preparar() => ctx = new BunitContext();

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<AltaDeTramo> Dibujar(Func<HttpRequestMessage, Task<HttpResponseMessage>> responder)
    {
        manejador = new ManejadorFalso(responder);
        ctx.Services.AddSingleton(new ClienteDeTramos(new HttpClient(manejador) { BaseAddress = ManejadorFalso.Base }));
        return ctx.Render<AltaDeTramo>();
    }

    private void Ver(IRenderedComponent<AltaDeTramo> cut, string momento)
    {
        TestContext.Out.WriteLine(momento);
        Imprimir(cut);
        foreach (var p in manejador.Pedidos) TestContext.Out.WriteLine($"  pedido: {p}");
    }

    [Test]
    public void Vacio_el_formulario_sin_avisos_y_Guardar_habilitado()
    {
        var cut = Dibujar(ManejadorFalso.Estado(HttpStatusCode.OK));
        Ver(cut, "al abrir:");

        Assert.That(Estado(cut), Is.EqualTo("Vacio"));
        Assert.That(Aviso(cut), Is.Null);
        Assert.That(cut.FindAll("[role=alert]"), Has.Count.EqualTo(1),
            "la región del aviso ya está, vacía, antes de que haya algo que anunciar");
        Assert.That(cut.Find("button[type=submit]").HasAttribute("disabled"), Is.False);
        Assert.That(cut.FindAll(".validation-message"), Is.Empty);
        Assert.That(manejador.Pedidos, Is.Empty, "abrir la pantalla no llama a la API");
    }

    [Test]
    public void Enviando_Guardar_deshabilitado_y_un_segundo_envio_no_manda_otro_pedido()
    {
        var respuesta = new TaskCompletionSource<HttpResponseMessage>();
        var cut = Dibujar(pedido => pedido.Method == HttpMethod.Post
            ? respuesta.Task
            : ManejadorFalso.Creado(TramoNuevo)(pedido));
        Cargar(cut, "RN99990040", "Pavimentada", "20", "31.5");

        Guardar(cut);
        Guardar(cut);   // el segundo envío llega mientras el primero espera
        Ver(cut, "mientras la API no contesta:");

        Assert.That(Estado(cut), Is.EqualTo("Enviando"));
        var boton = cut.Find("button[type=submit]");
        Assert.That(boton.HasAttribute("disabled"), Is.True);
        Assert.That(boton.TextContent.Trim(), Is.EqualTo(TextosDelAlta.Guardando));
        Assert.That(manejador.Pedidos, Has.Count.EqualTo(1), "un solo POST");

        var creado = new HttpResponseMessage(HttpStatusCode.Created);
        creado.Headers.Location = new Uri(ManejadorFalso.Base, $"api/tramos/{TramoNuevo.Id}");
        respuesta.SetResult(creado);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo("Exito"));
        Ver(cut, "cuando contesta 201:");
    }

    [Test]
    public void Exito_201_dice_Tramo_guardado_y_muestra_el_tramo_que_publica_la_API()
    {
        var cut = Dibujar(ManejadorFalso.Creado(TramoNuevo));
        Cargar(cut, "rn99990040", "Pavimentada", "20", "31.5");

        Guardar(cut);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo("Exito"));
        Ver(cut, "después del 201:");

        Assert.That(cut.Find("[role=status]").TextContent.Trim(), Is.EqualTo("Tramo RN99990040 guardado."),
            "el código como lo guardó la API, no como se tipeó");
        var valores = cut.FindAll(".field__value").Select(v => v.TextContent.Trim()).ToArray();
        TestContext.Out.WriteLine($"  datos: {string.Join(" | ", valores)}");
        Assert.That(valores, Is.EqualTo(new[] { "RN99990040", "Pavimentada", "20 km", "31,5 km" }));
        Assert.That(manejador.Pedidos.Select(p => p.Split(' ')[0] + " " + p.Split(' ')[1]),
            Is.EqualTo(new[] { "POST /api/tramos", $"GET /api/tramos/{TramoNuevo.Id}" }),
            "el acuse sale de lo que la API guardó: se vuelve a leer");
        Assert.That(cut.FindAll("form"), Is.Empty, "el formulario se va: la acción siguiente es cargar otro");
    }

    [TestCase("Codigo", "codigo", "RN12340010", "La ruta RN1234 no existe.")]
    [TestCase("Codigo", "codigo", "RN99990040", "Ya existe un tramo con el código RN99990040.")]
    [TestCase("ProgresivaOrigenKm", "origen", "RN99990040", "La progresiva de origen no puede pasar de 999999.999 km.")]
    [TestCase("ProgresivaDestinoKm", "destino", "RN99990040", "La progresiva de destino tiene que ser mayor que la de origen.")]
    public void Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda(string campo, string id, string codigo, string regla)
    {
        var cut = Dibujar(ManejadorFalso.Problema(422, regla, new() { [campo] = [regla] }));
        Cargar(cut, codigo, "Pavimentada", "20", "31.5");

        Guardar(cut);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo("ErrorDeEntrada"));
        Ver(cut, $"después del 422 ({campo}):");

        Assert.That(MensajeDe(cut, id), Is.EqualTo(regla), "el texto de la regla, al lado de su campo");
        Assert.That(cut.FindAll(".validation-message"), Has.Count.EqualTo(1), "sólo ese campo");
        Assert.That(cut.Find($"#{id}").ClassList, Does.Contain("invalid"));
        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.EqualTo(TextosDelAlta.ResumenDeEntrada));
        Assert.That(cut.Find("#codigo").GetAttribute("value"), Is.EqualTo(codigo), "lo tipeado, intacto");
        Assert.That(cut.Find("#destino").GetAttribute("value"), Is.EqualTo("31.5"));
        Assert.That(cut.Find("button[type=submit]").HasAttribute("disabled"), Is.False, "se corrige y se vuelve a guardar");
    }

    [Test]
    public void Un_400_por_la_superficie_que_falta_pone_el_texto_del_panel_no_el_del_framework()
    {
        var cut = Dibujar(ManejadorFalso.Problema(400, null,
            new() { ["Superficie"] = ["The Superficie field is required."] }));
        Cargar(cut, "RN99990040", "", "20", "31.5");

        Guardar(cut);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo("ErrorDeEntrada"));
        Ver(cut, "después del 400:");

        Assert.That(MensajeDe(cut, "superficie"), Is.EqualTo("Elegí la superficie: pavimentada o no pavimentada."));
        Assert.That(cut.Markup, Does.Not.Contain("field is required"));
        Assert.That(manejador.Pedidos.Single(), Does.Contain("\"superficie\":null"), "la superficie vacía viaja como null");
    }

    [Test]
    public void Al_cambiar_el_campo_marcado_su_mensaje_se_va()
    {
        var cut = Dibujar(ManejadorFalso.Problema(422, "La ruta RN1234 no existe.",
            new() { ["Codigo"] = ["La ruta RN1234 no existe."] }));
        Cargar(cut, "RN12340010", "Pavimentada", "20", "31.5");
        Guardar(cut);
        Esperar(cut);
        Assert.That(MensajeDe(cut, "codigo"), Is.Not.Null);

        cut.Find("#codigo").Change("RN99990040");
        Ver(cut, "después de corregir el código:");

        Assert.That(MensajeDe(cut, "codigo"), Is.Null);
    }

    [TestCase(HttpStatusCode.Forbidden)]
    [TestCase(HttpStatusCode.Unauthorized)]
    public void Sin_permiso_dice_quien_lo_da(HttpStatusCode estado)
    {
        var cut = Dibujar(ManejadorFalso.Estado(estado));
        Cargar(cut, "RN99990040", "Pavimentada", "20", "31.5");

        Guardar(cut);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo("SinPermiso"));
        Ver(cut, $"después del {(int)estado}:");

        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.EqualTo(TextosDelAlta.SinPermiso));
    }

    [Test]
    public void Sin_respuesta_indisponible_lo_cargado_queda_y_se_puede_volver_a_guardar()
    {
        var cut = Dibujar(ManejadorFalso.SinRespuesta());
        Cargar(cut, "RN99990040", "Pavimentada", "20", "31.5");

        Guardar(cut);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo("Indisponible"));
        Ver(cut, "sin respuesta de la API:");

        var aviso = cut.Find("[role=alert]");
        Assert.That(aviso.TextContent.Trim(), Is.EqualTo(TextosDelAlta.Indisponible));
        Assert.That(aviso.ClassList, Does.Contain("alerta--aviso"));
        Assert.That(cut.Find("#codigo").GetAttribute("value"), Is.EqualTo("RN99990040"));
        Assert.That(cut.Find("button[type=submit]").HasAttribute("disabled"), Is.False);
    }

    [TestCase(HttpStatusCode.ServiceUnavailable, "Indisponible")]
    [TestCase(HttpStatusCode.InternalServerError, "ErrorInesperado")]
    public void Un_5xx_es_indisponible_o_inesperado(HttpStatusCode estado, string esperado)
    {
        var cut = Dibujar(ManejadorFalso.Estado(estado));
        Cargar(cut, "RN99990040", "Pavimentada", "20", "31.5");

        Guardar(cut);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo(esperado));
        Ver(cut, $"después del {(int)estado}:");

        var texto = cut.Find("[role=alert]").TextContent.Trim();
        Assert.That(texto, Is.EqualTo(esperado == "Indisponible"
            ? TextosDelAlta.Indisponible
            : TextosDelAlta.Inesperado((int)estado)));
    }

    [Test]
    public void Cargar_otro_vuelve_al_formulario_vacio()
    {
        var cut = Dibujar(ManejadorFalso.Creado(TramoNuevo));
        Cargar(cut, "RN99990040", "Pavimentada", "20", "31.5");
        Guardar(cut);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo("Exito"));

        cut.Find("button.btn--primario").Click();
        Ver(cut, "después de «Cargar otro tramo»:");

        Assert.That(Estado(cut), Is.EqualTo("Vacio"));
        Assert.That(cut.Find("#codigo").GetAttribute("value") ?? "", Is.Empty);
    }
}
