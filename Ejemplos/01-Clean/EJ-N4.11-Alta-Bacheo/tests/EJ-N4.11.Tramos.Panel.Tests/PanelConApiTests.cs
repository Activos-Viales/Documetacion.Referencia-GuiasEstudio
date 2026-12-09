using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Api;
using Tramos.Panel.Components.Formularios;

namespace Tramos.Panel.Tests;

/// <summary>
/// El formulario contra la API de verdad, por loopback: la API corre aparte, con su base migrada y sembrada con el
/// conjunto de ejemplo, y su dirección llega en la variable Api__BaseUrl (la misma clave que lee el panel).
/// Sin la variable, quedan ignoradas. Escriben en la base: se corren una vez, sobre una base recién sembrada.
/// </summary>
[Category("Api")]
[NonParallelizable]
public class PanelConApiTests
{
    private BunitContext ctx = null!;
    private ClienteDeBacheos api = null!;

    [SetUp]
    public void Preparar()
    {
        var direccion = Environment.GetEnvironmentVariable("Api__BaseUrl") ?? "";
        if (direccion == "")
            Assert.Ignore("Sin API: falta la variable Api__BaseUrl.");

        ctx = new BunitContext();
        api = new ClienteDeBacheos(new HttpClient { BaseAddress = new Uri(direccion) });
        ctx.Services.AddSingleton(api);
    }

    [TearDown]
    public void Limpiar() => ctx?.Dispose();

    private IRenderedComponent<FormularioDeBacheo> CargarYEnviar(string tramo, string progresiva, string area)
    {
        var cut = ctx.Render<FormularioDeBacheo>();
        cut.Find("#tramo").Change(tramo);
        cut.Find("#progresiva").Change(progresiva);
        cut.Find("#area").Change(area);
        cut.Find("form").Submit();
        return cut;
    }

    [Test]
    public void La_progresiva_fuera_del_tramo_la_rechaza_la_API_y_el_mensaje_queda_en_su_campo()
    {
        var cut = CargarYEnviar("RN99990020", "13", "1.80");

        cut.Hasta(() => cut.FindAll(".validation-message"), Has.Count.EqualTo(1),
            TimeSpan.FromSeconds(10));
        var mensaje = cut.Find("#progresiva").ParentElement!.QuerySelector(".validation-message")!.TextContent.Trim();
        TestContext.Out.WriteLine($"Mensaje al lado de la progresiva: {mensaje}");

        Assert.That(mensaje, Does.StartWith("El bacheo tiene que estar dentro del tramo"));
        Assert.That(cut.FindAll("[role=alert]"), Is.Empty);
    }

    [Test]
    public void Un_tramo_que_no_existe_lo_rechaza_la_API_y_el_mensaje_queda_en_el_tramo()
    {
        var cut = CargarYEnviar("RN99990099", "3.25", "1.80");

        cut.Hasta(() => cut.FindAll(".validation-message"), Has.Count.EqualTo(1),
            TimeSpan.FromSeconds(10));
        var mensaje = cut.Find("#tramo").ParentElement!.QuerySelector(".validation-message")!.TextContent.Trim();
        TestContext.Out.WriteLine($"Mensaje al lado del tramo: {mensaje}");

        Assert.That(mensaje, Is.EqualTo("No existe el tramo RN99990099."));
    }

    [Test]
    public async Task El_alta_valida_va_a_la_lista_y_la_lista_del_servidor_la_trae()
    {
        var cut = CargarYEnviar("RN99990020", "3.75", "2.40");

        var navegacion = ctx.Services.GetRequiredService<NavigationManager>();
        cut.Hasta(() => navegacion.Uri, Does.Contain("bacheos?nuevo="), TimeSpan.FromSeconds(10));
        var id = Guid.Parse(navegacion.Uri[(navegacion.Uri.IndexOf("nuevo=", StringComparison.Ordinal) + 6)..]);
        TestContext.Out.WriteLine($"El panel fue a: {navegacion.Uri}");

        var lista = await api.TodosAsync();
        foreach (var b in lista!) TestContext.Out.WriteLine($"  {b}");
        Assert.That(lista!.Any(b => b.Id == id && b.Tramo == "RN99990020" && b.Estado == "Detectado"));
    }
}
