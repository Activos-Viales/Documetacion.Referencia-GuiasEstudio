using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Alta;
using Tramos.Panel.Components.Pages;
using static Tramos.Panel.Tests.Alta.Pantalla;

namespace Tramos.Panel.Tests.Alta;

/// <summary>
/// La pantalla de alta contra la API de verdad, que corre aparte y escucha en la dirección de la variable
/// Api__TramosPruebas (por ejemplo, http://127.0.0.1:5071/), sobre la base recién sembrada con el conjunto de ejemplo
/// del caso (tests/EJ-N4.10.Tramos.Semilla). Las pruebas van en orden: la primera da de alta RN99990040 y la segunda
/// lo repite. Sin la variable, quedan ignoradas, no fallan.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class AltaContraLaApiTests
{
    public const string Variable = "Api__TramosPruebas";

    private Uri api = null!;
    private BunitContext ctx = null!;

    [OneTimeSetUp]
    public async Task BuscarLaApi()
    {
        var variable = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (variable == "")
            Assert.Ignore($"Sin API: falta la variable {Variable}.");
        api = new Uri(variable);

        using var http = new HttpClient { BaseAddress = api };
        var capas = await http.GetStringAsync("capas");
        TestContext.Out.WriteLine($"GET {api}capas -> {capas}");
    }

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        ctx.Services.AddSingleton(new ClienteDeTramos(new HttpClient { BaseAddress = api }));
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<AltaDeTramo> Intentar(string codigo, string superficie, string origen, string destino, string esperado)
    {
        var cut = ctx.Render<AltaDeTramo>();
        Cargar(cut, codigo, superficie, origen, destino);
        TestContext.Out.WriteLine($"alta de «{codigo}», «{superficie}», de «{origen}» a «{destino}»:");

        Guardar(cut);
        Esperar(cut);
        Imprimir(cut);
        Assert.That(Estado(cut), Is.EqualTo(esperado));
        return cut;
    }

    [Test, Order(1)]
    public void Alta_valida_la_API_la_guarda_y_la_pantalla_muestra_lo_que_publico()
    {
        var cut = Intentar("RN99990040", "Pavimentada", "20", "31.5", "Exito");

        Assert.That(cut.Find("[role=status]").TextContent.Trim(), Is.EqualTo("Tramo RN99990040 guardado."));
        Assert.That(cut.FindAll(".field__value").Select(v => v.TextContent.Trim()),
            Is.EqualTo(new[] { "RN99990040", "Pavimentada", "20 km", "31,5 km" }));
    }

    [Test, Order(2)]
    public void El_mismo_codigo_otra_vez_el_mensaje_va_debajo_del_codigo()
    {
        var cut = Intentar("RN99990040", "Pavimentada", "20", "31.5", "ErrorDeEntrada");

        Assert.That(MensajeDe(cut, "codigo"), Is.EqualTo("Ya existe un tramo con el código RN99990040."));
        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.EqualTo(TextosDelAlta.ResumenDeEntrada));
    }

    [Test, Order(3)]
    public void Una_ruta_que_no_existe_el_mensaje_va_debajo_del_codigo()
    {
        var cut = Intentar("RN12340010", "Pavimentada", "0", "5", "ErrorDeEntrada");

        Assert.That(MensajeDe(cut, "codigo"), Is.EqualTo("La ruta RN1234 no existe."));
        Assert.That(cut.Find("#codigo").GetAttribute("value"), Is.EqualTo("RN12340010"), "lo tipeado, intacto");
    }

    [Test, Order(4)]
    public void Un_codigo_con_otro_formato_el_mensaje_dice_el_formato_esperado()
    {
        var cut = Intentar("RX12", "Pavimentada", "0", "5", "ErrorDeEntrada");

        Assert.That(MensajeDe(cut, "codigo"), Does.StartWith("El código de tramo «RX12» no tiene el formato esperado"));
    }

    [Test, Order(5)]
    public void Destino_igual_al_origen_el_mensaje_va_debajo_del_destino()
    {
        var cut = Intentar("RN99990050", "NoPavimentada", "31.5", "31.5", "ErrorDeEntrada");

        Assert.That(MensajeDe(cut, "destino"), Is.EqualTo("La progresiva de destino tiene que ser mayor que la de origen."));
        Assert.That(MensajeDe(cut, "codigo"), Is.Null);
    }

    [Test, Order(6)]
    public void Una_progresiva_fuera_del_diccionario_el_mensaje_va_debajo_del_origen()
    {
        var cut = Intentar("RN99990050", "NoPavimentada", "1000000", "1000001", "ErrorDeEntrada");

        Assert.That(MensajeDe(cut, "origen"), Is.EqualTo("La progresiva de origen no puede pasar de 999999.999 km."));
    }

    [Test, Order(7)]
    public void Sin_superficie_la_API_responde_400_y_el_panel_pone_su_texto()
    {
        var cut = Intentar("RN99990050", "", "31.5", "40", "ErrorDeEntrada");

        Assert.That(MensajeDe(cut, "superficie"), Is.EqualTo("Elegí la superficie: pavimentada o no pavimentada."));
    }
}
