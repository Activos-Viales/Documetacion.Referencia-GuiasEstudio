using System.Text;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Tramos.E2E;

/// <summary>
/// La base de los casos E2E. Hereda de <see cref="PageTest"/>, que le da a cada caso una página nueva en su propio
/// contexto de navegador. Agrega tres cosas:
/// - el navegador no se lanza aquí: se conecta al servidor de Playwright que corre en otro contenedor
///   (la variable E2E__Navegador, por ejemplo ws://navegador:3000/);
/// - la dirección del panel (E2E__Panel) es la base de cada GotoAsync, con la cultura argentina;
/// - <see cref="AbrirAsync"/> devuelve el control recién cuando el circuito de Blazor dibujó la página.
/// Sin las dos variables, los casos quedan ignorados: no fallan.
/// </summary>
public abstract class E2EBase : PageTest
{
    public const string VariableDelPanel = "E2E__Panel";
    public const string VariableDelNavegador = "E2E__Navegador";

    private static string Variable(string nombre)
    {
        var valor = Environment.GetEnvironmentVariable(nombre) ?? "";
        if (valor == "")
            Assert.Ignore($"Sin sistema: falta la variable {nombre}.");
        return valor;
    }

    /// <summary>El navegador está en otro contenedor: Playwright se conecta a su servidor en vez de lanzarlo.</summary>
    public override Task<(string, BrowserTypeConnectOptions?)?> ConnectOptionsAsync() =>
        Task.FromResult<(string, BrowserTypeConnectOptions?)?>((Variable(VariableDelNavegador), null));

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = Variable(VariableDelPanel),
        // Los números se muestran con la cultura del panel; el navegador habla como una persona de aquí.
        Locale = "es-AR",
        TimezoneId = "America/Argentina/Buenos_Aires",
    };

    /// <summary>
    /// Abre una ruta del panel y espera a que el circuito de Blazor haya dibujado la página.
    ///
    /// El panel es Interactive Server: primero llega el HTML prerenderizado, con el formulario ya visible pero sin nadie
    /// del otro lado; después el navegador abre el circuito (un WebSocket a /_blazor) y el servidor manda el primer
    /// dibujo (un mensaje JS.RenderBatch). Lo que se escriba antes de ese dibujo se pierde, porque el componente vuelve
    /// a empezar. El panel de EJ-N4.10 no publica un testigo de «listo», así que la prueba mira el circuito mismo: se
    /// suscribe antes de navegar, para no perder el mensaje.
    /// </summary>
    protected async Task AbrirAsync(string ruta)
    {
        var dibujado = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void AlAbrirUnWebSocket(object? _, IWebSocket ws)
        {
            if (!ws.Url.Contains("/_blazor")) return;
            ws.FrameReceived += (_, mensaje) =>
            {
                if (Texto(mensaje).Contains("JS.RenderBatch")) dibujado.TrySetResult();
            };
        }

        Page.WebSocket += AlAbrirUnWebSocket;
        try
        {
            await Page.GotoAsync(ruta);
            await dibujado.Task.WaitAsync(TimeSpan.FromSeconds(15));
        }
        finally
        {
            Page.WebSocket -= AlAbrirUnWebSocket;
        }
    }

    // El circuito habla en binario (MessagePack): el nombre del mensaje viaja como texto dentro de los bytes.
    private static string Texto(IWebSocketFrame mensaje) =>
        mensaje.Text ?? Encoding.UTF8.GetString(mensaje.Binary ?? []);

    /// <summary>
    /// Si el caso falló, deja en la salida lo que veía la persona en ese momento: el estado de la pantalla y los avisos.
    /// Es lo primero que se mira para saber si falló el sistema o la prueba.
    /// </summary>
    [TearDown]
    public async Task ContarLoQueSeVeia()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status != NUnit.Framework.Interfaces.TestStatus.Failed) return;
        var estado = await Page.Locator(".alta").GetAttributeAsync("data-estado", new() { Timeout = 2000 });
        TestContext.Out.WriteLine($"Lo que veía la persona: estado «{estado}».");
        foreach (var aviso in await Page.Locator("[role=alert], [role=status], .validation-message").AllInnerTextsAsync())
            if (!string.IsNullOrWhiteSpace(aviso))
                TestContext.Out.WriteLine($"  aviso: «{aviso.Trim()}»");
    }
}
