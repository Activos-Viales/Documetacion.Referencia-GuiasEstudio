using System.Globalization;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Tramos.E2E.Panel;

/// <summary>Un tramo como lo muestra la pantalla; las progresivas son valores, no textos (E-10).</summary>
public sealed record TramoEnPantalla(string Codigo, string Superficie, decimal ProgresivaInicial, decimal ProgresivaFinal);

/// <summary>La confirmación «Tramo creado».</summary>
public sealed record ConfirmacionDelAlta(string Identificador, TramoEnPantalla Tramo);

/// <summary>La pantalla «Nuevo tramo» (contracts/pantallas.md): controles por etiqueta, resultado por rol.</summary>
public sealed class PantallaNuevoTramo(IPage pagina)
{
    public const string Codigo = "Código";
    public const string Superficie = "Superficie";
    public const string ProgresivaInicial = "Progresiva inicial (km)";
    public const string ProgresivaFinal = "Progresiva final (km)";

    /// <summary>La región <c>role=status</c> con el encabezado «Tramo creado».</summary>
    public ILocator Confirmacion => pagina.GetByRole(AriaRole.Status).Filter(new()
    {
        Has = pagina.GetByRole(AriaRole.Heading, new() { Name = "Tramo creado", Exact = true }),
    });

    /// <summary>Un rechazo que no es de un campo (403 y otros).</summary>
    public ILocator Aviso => pagina.GetByRole(AriaRole.Alert);

    /// <summary>
    /// Los motivos junto a un campo: los <c>.validation-message</c> del mismo contenedor que el control con esa
    /// etiqueta (E-08; SC-005 de la 001).
    /// </summary>
    public ILocator MotivosDe(string etiqueta) =>
        pagina.GetByLabel(etiqueta, new() { Exact = true }).Locator("xpath=..").Locator(".validation-message");

    /// <summary>Los motivos junto a cualquiera de las dos progresivas.</summary>
    public ILocator MotivosDeProgresivas => MotivosDe(ProgresivaInicial).Or(MotivosDe(ProgresivaFinal));

    /// <param name="superficie">Nula: queda en «(elegir)».</param>
    public async Task CompletarAsync(string codigo, string? superficie, decimal inicial, decimal final)
    {
        await pagina.GetByLabel(Codigo, new() { Exact = true }).FillAsync(codigo);
        if (superficie is not null)
            await pagina.GetByLabel(Superficie, new() { Exact = true })
                .SelectOptionAsync(new SelectOptionValue { Label = superficie });
        // Con punto: es lo que acepta un <input type="number"> en cualquier idioma del navegador.
        await pagina.GetByLabel(ProgresivaInicial, new() { Exact = true })
            .FillAsync(inicial.ToString(CultureInfo.InvariantCulture));
        await pagina.GetByLabel(ProgresivaFinal, new() { Exact = true })
            .FillAsync(final.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Aprieta «Guardar» y espera que la pantalla muestre un resultado: confirmación, aviso o motivos (E-09).</summary>
    public async Task GuardarAsync()
    {
        await pagina.GetByRole(AriaRole.Button, new() { Name = "Guardar", Exact = true }).ClickAsync();
        await Expect(Confirmacion.Or(Aviso).Or(pagina.Locator("main .validation-message")).First).ToBeVisibleAsync();
    }

    /// <summary>
    /// Que alguno de los motivos ya mostrados contenga todas las frases. Se compara por contenido (contracts/pantallas.md,
    /// «Textos que verifican los casos»); si falla, el informe dice dónde, qué se esperaba y qué se leyó (FR-011).
    /// </summary>
    public async Task VerificarMotivoAsync(string criterio, string donde, ILocator motivos, params string[] frases)
    {
        var leidos = await motivos.AllInnerTextsAsync();
        if (leidos.Any(motivo => frases.All(frase => motivo.Contains(frase, StringComparison.Ordinal))))
            return;

        Assert.Fail(
            $"{criterio}: se esperaba {donde} un motivo con «{string.Join("», «", frases)}».{Environment.NewLine}" +
            $"Motivos leídos ahí: {(leidos.Count == 0 ? "ninguno" : "«" + string.Join("», «", leidos) + "»")}.{Environment.NewLine}" +
            $"La pantalla mostró:{Environment.NewLine}{await TextoDeLaPaginaAsync()}");
    }

    /// <summary>Todo lo que muestra la página, para decir en el informe qué se leyó (FR-011).</summary>
    public Task<string> TextoDeLaPaginaAsync() => pagina.Locator("main").InnerTextAsync();

    public async Task<ConfirmacionDelAlta> LeerConfirmacionAsync()
    {
        if (await Confirmacion.CountAsync() == 0)
            Assert.Fail($"Se esperaba «Tramo creado» y la pantalla mostró:{Environment.NewLine}{await TextoDeLaPaginaAsync()}");

        return new ConfirmacionDelAlta(
            await DatoAsync("Identificador"),
            new TramoEnPantalla(
                await DatoAsync("Código"),
                await DatoAsync("Superficie"),
                LeerKilometros(await DatoAsync("Progresiva inicial")),
                LeerKilometros(await DatoAsync("Progresiva final"))));
    }

    /// <summary>
    /// Un número como lo muestra el panel («12.350 km» o «12.350»): sin el sufijo y con la cultura invariante, que es
    /// la del proceso del panel en el contenedor (E-10).
    /// </summary>
    public static decimal LeerKilometros(string texto)
    {
        var numero = texto.Trim();
        if (numero.EndsWith(" km", StringComparison.Ordinal))
            numero = numero[..^3].TrimEnd();
        if (!decimal.TryParse(numero, NumberStyles.Number, CultureInfo.InvariantCulture, out var valor))
            Assert.Fail($"La pantalla mostró «{texto}» donde se esperaba un número de kilómetros.");
        return valor;
    }

    /// <summary>El <c>dd</c> que sigue al <c>dt</c> con ese nombre.</summary>
    private async Task<string> DatoAsync(string nombre) =>
        (await Confirmacion
            .Locator($"xpath=.//dt[normalize-space(.)='{nombre}']/following-sibling::dd[1]")
            .InnerTextAsync()).Trim();
}
