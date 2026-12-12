using Microsoft.Playwright;
using Tramos.E2E.Entorno;
using static Microsoft.Playwright.Assertions;

namespace Tramos.E2E.Panel;

/// <summary>
/// Lo que hace la persona en el panel, en su vocabulario (E-06, E-08). La única navegación directa es abrir la raíz;
/// todo lo demás es por el menú, dentro del mismo circuito (la sesión del panel vive en él).
/// </summary>
public sealed class Persona(IPage pagina, Uri panel)
{
    private ILocator Menu => pagina.GetByRole(AriaRole.Navigation);

    public async Task AbrirElPanelAsync()
    {
        var dibujo = PrimerDibujo.RegistrarAsync(pagina);
        await pagina.GotoAsync(panel.AbsoluteUri);
        try
        {
            await dibujo.WaitAsync(TimeSpan.FromMilliseconds(CasoDePuntaAPunta.EsperaPorDefecto));
        }
        catch (TimeoutException)
        {
            Assert.Fail($"El panel en {panel} no dibujó: no llegó «JS.RenderBatch» por el circuito de Blazor.");
        }
    }

    public async Task IngresarAsync(PersonaSimulada quien)
    {
        await Enlace("Ingresar").ClickAsync();
        await pagina.GetByLabel("Token", new() { Exact = true }).FillAsync(quien.Token);
        await pagina.GetByRole(AriaRole.Button, new() { Name = "Ingresar", Exact = true }).ClickAsync();
        await Expect(pagina.GetByRole(AriaRole.Status).Filter(new() { HasText = "Ingresaste" })).ToBeVisibleAsync();
    }

    public Task IrANuevoTramoAsync() => IrAsync("Nuevo tramo");

    public Task IrATramosDeRutaAsync() => IrAsync("Tramos de una ruta");

    /// <summary>
    /// Abre la página del menú y espera su título: así nada se toca en la página anterior mientras se dibuja la nueva.
    /// </summary>
    private async Task IrAsync(string nombre)
    {
        await Enlace(nombre).ClickAsync();
        await Expect(pagina.GetByRole(AriaRole.Heading, new() { Name = nombre, Exact = true, Level = 1 }))
            .ToBeVisibleAsync();
    }

    private ILocator Enlace(string nombre) =>
        Menu.GetByRole(AriaRole.Link, new() { Name = nombre, Exact = true });
}
