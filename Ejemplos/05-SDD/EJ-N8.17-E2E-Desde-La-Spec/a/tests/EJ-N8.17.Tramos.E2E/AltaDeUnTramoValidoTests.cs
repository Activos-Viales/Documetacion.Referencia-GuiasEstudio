using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Playwright;

namespace Tramos.E2E;

/// <summary>
/// La historia P1 de la spec (`specs/001-alta-tramo/spec.md`, «User Story 1 - Dar de alta un tramo válido»), en un
/// navegador. El caso sale del escenario CA-1.1, palabra por palabra:
///   Dado que existe la ruta RN9999 y no existe en la red ningún tramo con el código RN99990040,
///   cuando la persona de carga da de alta el tramo RN99990040, con superficie Pavimentada, progresiva inicial
///   12,350 km y progresiva final 18,900 km,
///   entonces el alta se acepta, el sistema le asigna un identificador y el tramo queda guardado en la red con
///   exactamente esos datos y como tramo de la ruta RN9999.
/// Las pruebas de integración ya cubren el 201 de la API; este caso cubre lo que ninguna de ellas toca: que una persona,
/// desde el panel, llega al mismo resultado.
/// El sistema es el de `compose.yaml` (la base, la API y el panel), con la base recién creada y la ruta RN9999 cargada.
/// </summary>
[Category("E2E")]
[NonParallelizable]
public class AltaDeUnTramoValidoTests : E2EBase
{
    public const string VariableDeLaApi = "E2E__Api";

    private sealed record TokenRespuesta(string Token);
    private sealed record TramoRespuesta(Guid Id, string Codigo, string Superficie, decimal ProgresivaInicial, decimal ProgresivaFinal);

    private static HttpClient Api() => new()
    {
        BaseAddress = new Uri(Environment.GetEnvironmentVariable(VariableDeLaApi)
            ?? throw new InvalidOperationException($"Falta la variable {VariableDeLaApi}.")),
    };

    // El token de desarrollo de la API (quickstart, «Preparar una ruta y dos tokens»). Sólo de desarrollo.
    private static async Task<string> TokenAsync(HttpClient api, string usuario, string rol)
    {
        var respuesta = await api.PostAsJsonAsync("desarrollo/tokens", new { usuario, rol });
        respuesta.EnsureSuccessStatusCode();
        return (await respuesta.Content.ReadFromJsonAsync<TokenRespuesta>())!.Token;
    }

    [Test]
    public async Task CA_1_1_La_persona_de_carga_da_de_alta_un_tramo_valido_desde_el_panel()
    {
        using var api = Api();
        var token = await TokenAsync(api, "ana.carga", "carga");
        var reloj = Stopwatch.StartNew();

        // Llegar: la persona ingresa con su token y va a «Nuevo tramo» por el menú, sin recargar la página.
        await AbrirAsync("ingresar");
        await Page.GetByLabel("Token").FillAsync(token);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Ingresar", Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Status)).ToContainTextAsync("Ingresaste");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Nuevo tramo", Exact = true }).ClickAsync();

        // Actuar: los datos de CA-1.1, cada control buscado por su etiqueta y el botón por su rol y su nombre.
        await Page.GetByLabel("Código").FillAsync("RN99990040");
        await Page.GetByLabel("Superficie").SelectOptionAsync("Pavimentada");
        await Page.GetByLabel("Progresiva inicial (km)").FillAsync("12.35");
        await Page.GetByLabel("Progresiva final (km)").FillAsync("18.9");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Guardar", Exact = true }).ClickAsync();

        // Verificar lo que ve la persona: el alta se aceptó, con un identificador y el código.
        var creado = Page.GetByRole(AriaRole.Status);
        await Expect(creado.GetByRole(AriaRole.Heading, new() { Name = "Tramo creado" })).ToBeVisibleAsync();
        await Expect(creado).ToContainTextAsync("RN99990040");
        reloj.Stop();
        TestContext.Out.WriteLine($"Del ingreso a «Tramo creado»: {reloj.Elapsed.TotalSeconds:0.0} s (el navegador, no una persona).");

        // Y desde afuera del panel: el tramo quedó en la red, con esos datos y como tramo de la ruta RN9999.
        api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var deLaRuta = await api.GetFromJsonAsync<List<TramoRespuesta>>("rutas/RN9999/tramos") ?? [];
        TestContext.Out.WriteLine("GET rutas/RN9999/tramos -> " + string.Join(", ",
            deLaRuta.Select(t => $"{t.Codigo} {t.Superficie} {t.ProgresivaInicial}-{t.ProgresivaFinal}")));
        Assert.That(deLaRuta.Select(t => (t.Codigo, t.Superficie, t.ProgresivaInicial, t.ProgresivaFinal)),
            Has.One.EqualTo(("RN99990040", "Pavimentada", 12.35m, 18.9m)));
        Assert.That(deLaRuta.Single(t => t.Codigo == "RN99990040").Id, Is.Not.EqualTo(Guid.Empty));
    }
}
