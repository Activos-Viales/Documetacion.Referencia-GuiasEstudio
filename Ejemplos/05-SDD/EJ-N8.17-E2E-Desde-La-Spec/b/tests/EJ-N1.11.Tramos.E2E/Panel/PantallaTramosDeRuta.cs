using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Tramos.E2E.Panel;

/// <summary>La pantalla «Tramos de una ruta» (contracts/pantallas.md).</summary>
public sealed class PantallaTramosDeRuta(IPage pagina)
{
    /// <summary>
    /// Busca la ruta y espera la tabla, el texto de ruta vacía o un aviso: recién entonces se pueden contar filas, para
    /// no dar por buena una ausencia antes de que la pantalla responda (E-09).
    /// </summary>
    public async Task BuscarAsync(string ruta)
    {
        await pagina.GetByLabel("Ruta", new() { Exact = true }).FillAsync(ruta);
        await pagina.GetByRole(AriaRole.Button, new() { Name = "Buscar", Exact = true }).ClickAsync();
        await Expect(pagina.GetByRole(AriaRole.Table)
                .Or(pagina.GetByText("no tiene tramos cargados"))
                .Or(pagina.GetByRole(AriaRole.Alert))
                .First)
            .ToBeVisibleAsync();
    }

    /// <summary>Las filas de la lista con una celda cuyo texto es exactamente el código.</summary>
    public async Task<IReadOnlyList<TramoEnPantalla>> FilasDeAsync(string codigo)
    {
        var filas = pagina.GetByRole(AriaRole.Row).Filter(new()
        {
            Has = pagina.GetByRole(AriaRole.Cell, new() { Name = codigo, Exact = true }),
        });

        var tramos = new List<TramoEnPantalla>();
        foreach (var fila in await filas.AllAsync())
        {
            var celdas = (await fila.GetByRole(AriaRole.Cell).AllInnerTextsAsync()).Select(c => c.Trim()).ToArray();
            if (celdas.Length != 4)
                Assert.Fail($"La fila de {codigo} tiene {celdas.Length} celdas: «{string.Join(" | ", celdas)}».");
            tramos.Add(new TramoEnPantalla(
                celdas[0],
                celdas[1],
                PantallaNuevoTramo.LeerKilometros(celdas[2]),
                PantallaNuevoTramo.LeerKilometros(celdas[3])));
        }
        return tramos;
    }

    /// <summary>Todo lo que muestra la página, para decir en el informe qué se leyó (FR-011).</summary>
    public Task<string> TextoDeLaPaginaAsync() => pagina.Locator("main").InnerTextAsync();
}
