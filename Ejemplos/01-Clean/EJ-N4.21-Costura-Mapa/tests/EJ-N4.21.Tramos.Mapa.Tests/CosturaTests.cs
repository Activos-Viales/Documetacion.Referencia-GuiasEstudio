using System.Text.Json.Nodes;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using NUnit.Framework;
using Tramos.Mapa;

namespace Tramos.Mapa.Tests;

/// <summary>
/// El lado .NET de la costura, sin navegador: bUnit pinta MapaTramo y NavegadorDePrueba hace de JavaScript.
/// La vista se compara con el fixture que consume la batería del bundle, y la llamada que main.js hizo en esa
/// batería (build/llamada-hacia-dotnet.json) se despacha a este componente como lo haría Blazor.
/// </summary>
public class CosturaTests
{
    private BunitContext contexto = default!;
    private NavegadorDePrueba navegador = default!;

    [SetUp]
    public void Crear()
    {
        contexto = new BunitContext();
        navegador = new NavegadorDePrueba();
        contexto.Services.AddSingleton<IJSRuntime>(navegador);
    }

    [TearDown]
    public void Cerrar()
    {
        foreach (var linea in navegador.Anotaciones)
            NUnit.Framework.TestContext.Out.WriteLine($"  JS ← {linea}");
        contexto.Dispose();
    }

    private IRenderedComponent<MapaTramo> Pintar(Action<AcuseDeActivacion>? alActivar = null)
    {
        var mapa = contexto.Render<MapaTramo>(p => p
            .Add(x => x.Vista, ProyectoDelBundle.VistaDelFixture())
            .Add(x => x.AlActivarTramo, alActivar ?? (_ => { })));
        // El import y montar terminan después del primer render, cuando "contesta" el navegador.
        Assert.That(navegador.Dibujado.Wait(TimeSpan.FromSeconds(5)), Is.True, "el componente no llegó a dibujar");
        mapa.InvokeAsync(() => { }).GetAwaiter().GetResult(); // deja terminar lo que el componente tenía en curso
        return mapa;
    }

    [Test]
    public void Importa_main_js_de_la_biblioteca_despues_del_primer_render_y_una_sola_vez()
    {
        var mapa = Pintar();
        mapa.Render(); // repintar no vuelve a importar ni a dibujar la misma vista

        Assert.That(navegador.Anotaciones, Has.Count.EqualTo(3));
        Assert.That(navegador.Anotaciones[0], Is.EqualTo("""import(["./_content/Tramos.Mapa/js/main.js"])"""));
        Assert.That(navegador.Anotaciones[1], Does.StartWith("modulo.montar("));
        Assert.That(navegador.Anotaciones[2], Does.StartWith("modulo.render("));
    }

    [Test]
    public void La_vista_que_sale_de_NET_es_la_del_fixture()
    {
        Pintar();

        var vistaEnviada = JsonNode.Parse(navegador.Argumentos["render"]!)!.AsArray()[1];
        var vistaDelFixture = ProyectoDelBundle.Fixture()["vista"];
        NUnit.Framework.TestContext.Out.WriteLine($"  vista enviada: {vistaEnviada!.ToJsonString()}");
        Assert.That(JsonNode.DeepEquals(vistaEnviada, vistaDelFixture), Is.True);
    }

    [Test]
    public async Task El_viaje_lo_que_main_js_manda_llega_al_EventCallback()
    {
        AcuseDeActivacion? recibido = null;
        Pintar(a => recibido = a);
        var llamada = ProyectoDelBundle.LlamadaHaciaDotNet();
        NUnit.Framework.TestContext.Out.WriteLine($"  main.js llamó a «{llamada.Metodo}» con {llamada.ArgsJson}");

        var resultado = await navegador.LlamarDesdeJavaScript(llamada.Metodo, navegador.IdDeLaReferencia(), llamada.ArgsJson);

        NUnit.Framework.TestContext.Out.WriteLine($"  .NET respondió: Success={resultado.Success} {resultado.Exception?.GetType().Name} {resultado.Exception?.Message}");
        Assert.That(resultado.Success, Is.True, resultado.Exception?.Message);
        var esperado = ProyectoDelBundle.Fixture()["acuse"]!;
        Assert.That(recibido, Is.Not.Null);
        Assert.That(recibido!.Tipo, Is.EqualTo(esperado["tipo"]!.GetValue<string>()));
        Assert.That(recibido.Version, Is.EqualTo(Contrato.Version));
        Assert.That(recibido.Id, Is.EqualTo(Guid.Parse(esperado["id"]!.GetValue<string>())));
        Assert.That(recibido.Codigo, Is.EqualTo(esperado["codigo"]!.GetValue<string>()));
        Assert.That(DateTimeOffset.TryParse(recibido.Momento, out _), Is.True);
        NUnit.Framework.TestContext.Out.WriteLine($"  EventCallback recibió: {recibido}");
    }

    [Test]
    public async Task Un_acuse_con_otra_version_del_contrato_no_llega()
    {
        AcuseDeActivacion? recibido = null;
        Pintar(a => recibido = a);
        var argsJson = """[{"tipo":"tramo-activado","version":2,"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","momento":"2026-12-09T12:00:00.000Z"}]""";

        var resultado = await navegador.LlamarDesdeJavaScript(Contrato.AlActivar, navegador.IdDeLaReferencia(), argsJson);

        NUnit.Framework.TestContext.Out.WriteLine($"  .NET respondió: Success={resultado.Success} {resultado.Exception?.Message}");
        Assert.That(resultado.Success, Is.False);
        Assert.That(resultado.Exception!.Message, Does.Contain("versión 2"));
        Assert.That(recibido, Is.Null);
    }

    [Test]
    public async Task Al_descartar_destruye_el_mapa_libera_el_modulo_y_suelta_la_referencia()
    {
        Pintar();
        var id = navegador.IdDeLaReferencia();

        await contexto.DisposeComponentsAsync();

        Assert.That(navegador.Anotaciones, Has.Some.StartsWith("modulo.destruir("));
        var resultado = await navegador.LlamarDesdeJavaScript(Contrato.AlActivar, id, "[]");
        NUnit.Framework.TestContext.Out.WriteLine($"  JavaScript llama después de descartar: {resultado.Exception?.Message}");
        Assert.That(resultado.Success, Is.False);
    }

    [Test]
    public async Task Con_el_circuito_cerrado_descartar_no_rompe_y_suelta_la_referencia()
    {
        Pintar();
        var id = navegador.IdDeLaReferencia();
        navegador.CircuitoCerrado = true;

        Assert.DoesNotThrowAsync(async () => await contexto.DisposeComponentsAsync());

        var resultado = await navegador.LlamarDesdeJavaScript(Contrato.AlActivar, id, "[]");
        Assert.That(resultado.Success, Is.False);
    }
}
