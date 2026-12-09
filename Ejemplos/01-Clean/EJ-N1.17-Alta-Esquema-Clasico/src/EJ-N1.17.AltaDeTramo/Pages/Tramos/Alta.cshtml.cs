using AltaDeTramo.Models;
using AltaDeTramo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AltaDeTramo.Pages.Tramos;

/// <summary>
/// La página del alta. El formulario llega directo a la clase de la tabla (Models.Tramo).
/// </summary>
public class AltaModel(TramoService service) : PageModel
{
    [BindProperty]
    public Tramo Tramo { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        // Las reglas de los atributos de Models.Tramo sólo se comprueban aquí.
        if (!ModelState.IsValid)
            return Page();

        try
        {
            await service.Guardar(Tramo, User.Identity?.Name ?? "anonimo");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }

        return RedirectToPage("Index");
    }
}
