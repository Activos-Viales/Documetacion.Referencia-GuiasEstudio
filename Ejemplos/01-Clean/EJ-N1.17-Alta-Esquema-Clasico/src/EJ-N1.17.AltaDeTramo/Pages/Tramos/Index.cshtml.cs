using AltaDeTramo.Models;
using AltaDeTramo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AltaDeTramo.Pages.Tramos;

/// <summary>
/// El listado de tramos, en HTML y en JSON (para el mapa o para otra pantalla).
/// </summary>
public class IndexModel(TramoService service) : PageModel
{
    public List<Tramo> Tramos { get; private set; } = [];

    public async Task OnGetAsync() => Tramos = await service.Listar();

    // GET /Tramos?handler=Lista: la lista, tal como sale de la tabla.
    public async Task<JsonResult> OnGetListaAsync() => new(await service.Listar());
}
