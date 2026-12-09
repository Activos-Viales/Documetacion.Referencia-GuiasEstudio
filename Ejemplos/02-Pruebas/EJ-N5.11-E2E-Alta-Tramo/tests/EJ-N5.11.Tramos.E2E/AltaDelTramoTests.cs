using System.Net.Http.Json;
using Microsoft.Playwright;

namespace Tramos.E2E;

/// <summary>
/// La promesa del alta del tramo (HC-2), en un navegador: «cargo un tramo pavimentado, lo guardo, leo que se guardó, y
/// cuando vuelvo a consultar, el tramo sigue ahí». El sistema es el de EJ-N4.10 (la base, la API y el panel), levantado
/// con compose sobre una base recién sembrada: el código RN99990040 no existe todavía.
/// La consulta se le pide a la API (E2E__Api): la lista de tramos del panel todavía muestra datos de ejemplo.
/// </summary>
[Category("E2E")]
[NonParallelizable]
public class AltaDelTramoTests : E2EBase
{
    public const string VariableDeLaApi = "E2E__Api";

    private sealed record TramoPublicado(string Codigo, string Superficie, decimal ProgresivaOrigenKm, decimal ProgresivaDestinoKm);

    [Test]
    public async Task ElTramoGuardadoSigueEnLaConsulta()
    {
        // Llegar: la pantalla de alta, con el circuito ya dibujado.
        await AbrirAsync("tramos/nuevo");

        // Actuar: lo que haría la persona, buscando cada control por su etiqueta y el botón por su rol y su nombre.
        await Page.GetByLabel("Código").FillAsync("RN99990040");
        await Page.GetByLabel("Superficie").SelectOptionAsync("Pavimentada");
        await Page.GetByLabel("Progresiva de origen (km)").FillAsync("20");
        await Page.GetByLabel("Progresiva de destino (km)").FillAsync("31.5");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Guardar", Exact = true }).ClickAsync();

        // Verificar lo que ve la persona: la pantalla pasó a «Exito» y el aviso lo dice con el código.
        await Expect(Page.Locator(".alta")).ToHaveAttributeAsync("data-estado", "Exito");
        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Tramo RN99990040 guardado.");

        // Y la recarga: se vuelve a consultar, desde afuera del panel. Un tramo que vivió sólo en la memoria del
        // circuito no aparecería aquí.
        using var api = new HttpClient { BaseAddress = new Uri(Environment.GetEnvironmentVariable(VariableDeLaApi)
            ?? throw new InvalidOperationException($"Falta la variable {VariableDeLaApi}.")) };
        var tramos = await api.GetFromJsonAsync<List<TramoPublicado>>("api/tramos?ruta=RN9999") ?? [];
        TestContext.Out.WriteLine("GET api/tramos?ruta=RN9999 -> " +
            string.Join(", ", tramos.Select(t => $"{t.Codigo} {t.Superficie} {t.ProgresivaOrigenKm}-{t.ProgresivaDestinoKm}")));

        Assert.That(tramos, Has.One.EqualTo(new TramoPublicado("RN99990040", "Pavimentada", 20m, 31.5m)));
    }
}
