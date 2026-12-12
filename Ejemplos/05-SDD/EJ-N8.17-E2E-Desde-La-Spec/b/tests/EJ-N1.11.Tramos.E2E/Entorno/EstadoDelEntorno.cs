using Microsoft.Playwright;

namespace Tramos.E2E.Entorno;

/// <summary>
/// Si los casos se ignoran, fallan o corren. Se comprueba una vez por corrida, la primera vez que un caso lo pide, en
/// el orden de E-05: variables → API → navegador → panel (el panel sólo se puede ver desde el navegador).
/// </summary>
public abstract record EstadoDelEntorno
{
    public static readonly TimeSpan LimiteDeLaApi = TimeSpan.FromSeconds(5);
    public static readonly TimeSpan LimiteDelNavegador = TimeSpan.FromSeconds(10);
    public static readonly TimeSpan LimiteDelPanel = TimeSpan.FromSeconds(10);

    private static readonly Lazy<Task<EstadoDelEntorno>> actual = new(ComprobarAsync);
    private static IPlaywright? playwright;
    private static IBrowser? navegador;

    public sealed record Ignorar(string Motivo) : EstadoDelEntorno;

    public sealed record Fallar(string Motivo) : EstadoDelEntorno;

    public sealed record Listo(
        IBrowser Navegador, Uri Panel, PersonaSimulada Carga, PersonaSimulada Consulta, CodigosDeLaCorrida Codigos)
        : EstadoDelEntorno;

    public static Task<EstadoDelEntorno> ObtenerAsync() => actual.Value;

    /// <summary>Cierra el navegador y Playwright si la comprobación llegó a crearlos.</summary>
    public static async Task CerrarAsync()
    {
        if (navegador is not null)
            await navegador.CloseAsync();
        playwright?.Dispose();
        navegador = null;
        playwright = null;
    }

    private static async Task<EstadoDelEntorno> ComprobarAsync()
    {
        // 1. Variables.
        var configuracion = Configuracion.Actual;
        if (!configuracion.Completa)
            return new Ignorar(
                $"Faltan {Configuracion.VariablePanel} / {Configuracion.VariableNavegador}: " +
                "la batería no sabe dónde está el sistema.");
        if (configuracion.Error is { } error)
            return new Fallar(error);
        var panel = configuracion.Panel!;
        var direccionDelNavegador = configuracion.Navegador!;

        // 2. La API responde y emite los tokens.
        PersonaSimulada carga, consulta;
        var tokens = new TokensDeDesarrollo(configuracion.Api, LimiteDeLaApi);
        try
        {
            carga = await tokens.CargaAsync();
            consulta = await tokens.ConsultaAsync();
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            return new Ignorar($"La API no responde en {configuracion.Api}");
        }
        catch (TokenNoEmitidoException e)
        {
            return new Fallar(
                $"La API respondió {(int)e.Estado} a /desarrollo/tokens: ¿no corre en Development? ({configuracion.Api})");
        }

        // 3. El navegador remoto responde.
        try
        {
            playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            navegador = await playwright.Chromium.ConnectAsync(
                direccionDelNavegador.AbsoluteUri,
                new BrowserTypeConnectOptions { Timeout = (float)LimiteDelNavegador.TotalMilliseconds });
        }
        catch (Exception e)
        {
            return new Fallar(
                $"El sistema está levantado pero el navegador no responde en {direccionDelNavegador}" +
                $"{Environment.NewLine}{e.Message}");
        }

        // 4. El navegador abre el panel.
        var contexto = await navegador.NewContextAsync();
        try
        {
            var pagina = await contexto.NewPageAsync();
            var respuesta = await pagina.GotoAsync(
                panel.AbsoluteUri, new PageGotoOptions { Timeout = (float)LimiteDelPanel.TotalMilliseconds });
            if (respuesta is null || !respuesta.Ok)
                return new Ignorar(
                    $"El panel no responde en {panel} (visto desde el navegador): respondió {respuesta?.Status}.");
        }
        catch (PlaywrightException)
        {
            return new Ignorar($"El panel no responde en {panel} (visto desde el navegador).");
        }
        finally
        {
            await contexto.CloseAsync();
        }

        return new Listo(navegador, panel, carga, consulta, new CodigosDeLaCorrida(configuracion.Api, consulta));
    }
}
