using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Alta;
using Tramos.Panel.Components.Pages;
using Tramos.Panel.Tests.Alta;
using static Tramos.Panel.Tests.Alta.Pantalla;

namespace Tramos.Panel.Tests.Accesibilidad;

/// <summary>
/// A11Y-ALTA-2 (WCAG 3.3.1) con los rechazos de la API de verdad, que corre aparte (variable Api__TramosPruebas,
/// como AltaContraLaApiTests). Sólo pedidos que la API rechaza y no escriben nada: se pueden repetir en cualquier orden.
/// Sin la variable, quedan ignoradas.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class AccesibilidadContraLaApiTests
{
    private Uri api = null!;
    private BunitContext ctx = null!;

    [OneTimeSetUp]
    public void BuscarLaApi()
    {
        var variable = Environment.GetEnvironmentVariable(AltaContraLaApiTests.Variable) ?? "";
        if (variable == "")
            Assert.Ignore($"Sin API: falta la variable {AltaContraLaApiTests.Variable}.");
        api = new Uri(variable);
    }

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        ctx.Services.AddSingleton(new ClienteDeTramos(new HttpClient { BaseAddress = api }));
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    [TestCase("RN12340010", "Pavimentada", "0", "5", "codigo", "La ruta RN1234 no existe.")]
    [TestCase("RN99990050", "NoPavimentada", "1000000", "1000001", "origen", "La progresiva de origen no puede pasar de 999999.999 km.")]
    [TestCase("RN99990050", "NoPavimentada", "31.5", "31.5", "destino", "La progresiva de destino tiene que ser mayor que la de origen.")]
    [TestCase("RN99990050", "", "31.5", "40", "superficie", "Elegí la superficie: pavimentada o no pavimentada.")]
    public void A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto(
        string codigo, string superficie, string origen, string destino, string id, string mensaje)
    {
        var cut = ctx.Render<AltaDeTramo>();
        Cargar(cut, codigo, superficie, origen, destino);
        Guardar(cut);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo("ErrorDeEntrada"));

        var raiz = cut.Find("div.alta");
        var faltas = Requisitos.ErrorIdentificadoYDescrito(raiz, id, mensaje, out var leido);
        faltas.AddRange(Requisitos.SoloLosCamposConError(raiz, id));
        TestContext.Out.WriteLine($"alta de «{codigo}», «{superficie}», de «{origen}» a «{destino}»: #{id} "
            + $"aria-invalid=\"{cut.Find($"#{id}").GetAttribute("aria-invalid")}\" -> «{leido}»");
        Assert.That(faltas, Is.Empty);
        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.EqualTo(TextosDelAlta.ResumenDeEntrada));
    }
}
