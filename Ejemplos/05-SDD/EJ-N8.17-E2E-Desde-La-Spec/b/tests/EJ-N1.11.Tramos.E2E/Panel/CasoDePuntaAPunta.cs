using Microsoft.Playwright;
using NUnit.Framework.Interfaces;
using Tramos.E2E.Entorno;

namespace Tramos.E2E.Panel;

/// <summary>
/// Base de los casos. No hereda de <c>PageTest</c>: ese <c>[SetUp]</c> abriría el navegador antes de decidir si el caso
/// se ignora (E-03). Cada caso tiene su contexto y su página (otra sesión, otro circuito); la conexión al navegador se
/// comparte en la corrida (E-06).
/// </summary>
public abstract class CasoDePuntaAPunta
{
    /// <summary>Espera por defecto de la página y de <c>Expect</c> (E-12).</summary>
    public const float EsperaPorDefecto = 20_000;

    private IBrowserContext? contexto;
    private EstadoDelEntorno.Listo entorno = null!;

    protected IPage Pagina { get; private set; } = null!;

    protected PersonaSimulada Carga => entorno.Carga;

    protected PersonaSimulada Consulta => entorno.Consulta;

    protected CodigosDeLaCorrida Codigos => entorno.Codigos;

    /// <summary>Lo que hace la persona en el panel: abrirlo, ingresar, ir por el menú.</summary>
    protected Persona Persona { get; private set; } = null!;

    protected PantallaNuevoTramo NuevoTramo { get; private set; } = null!;

    protected PantallaTramosDeRuta TramosDeRuta { get; private set; } = null!;

    [SetUp]
    public async Task AbrirLaPaginaAsync()
    {
        switch (await EstadoDelEntorno.ObtenerAsync())
        {
            case EstadoDelEntorno.Ignorar ignorar:
                Assert.Ignore(ignorar.Motivo);
                break;
            case EstadoDelEntorno.Fallar fallar:
                Assert.Fail(fallar.Motivo);
                break;
            case EstadoDelEntorno.Listo listo:
                entorno = listo;
                break;
        }

        contexto = await entorno.Navegador.NewContextAsync();
        Pagina = await contexto.NewPageAsync();
        Pagina.SetDefaultTimeout(EsperaPorDefecto);
        Assertions.SetDefaultExpectTimeout(EsperaPorDefecto);

        Persona = new Persona(Pagina, entorno.Panel);
        NuevoTramo = new PantallaNuevoTramo(Pagina);
        TramosDeRuta = new PantallaTramosDeRuta(Pagina);
    }

    [TearDown]
    public async Task CerrarLaPaginaAsync()
    {
        if (contexto is null)
            return;

        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
                await CapturarAsync();
        }
        finally
        {
            await contexto.CloseAsync();
            contexto = null;
        }
    }

    /// <summary>Captura de la página completa, adjunta al resultado (FR-011, E-14).</summary>
    private async Task CapturarAsync()
    {
        var carpeta = Path.Combine(TestContext.CurrentContext.WorkDirectory, "capturas");
        Directory.CreateDirectory(carpeta);
        var archivo = Path.Combine(carpeta, $"{TestContext.CurrentContext.Test.Name}.png");
        await Pagina.ScreenshotAsync(new PageScreenshotOptions { Path = archivo, FullPage = true });
        TestContext.AddTestAttachment(archivo, "Pantalla al fallar");
    }
}
