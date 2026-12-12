using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tramos.Capa;
using Tramos.Contracts.Cuentas;
using Tramos.Infrastructure.Id3;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// Propio de ID-3. La capa publicada, como GeoJSON (application/geo+json), para el mapa del panel. Lee quien lee
/// (niveles 1, 2 y 4, la política «Lectura»), con la sesión del sistema; la API la lee con la cuenta de consulta.
/// Un tramo sin dibujo no entra: va por nombre en el encabezado X-Tramos-Sin-Dibujo (como en EJ-N9.I).
/// </summary>
[ApiController]
[Route("api/capa")]
public sealed class CapaController(CapaPublicada capa) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = Politicas.Lectura)]
    public async Task<IActionResult> Obtener(CancellationToken cancelacion)
    {
        var leida = await capa.LeerAsync(cancelacion);
        Response.Headers["X-Tramos-Sin-Dibujo"] = leida.SinDibujo.Count == 0 ? "ninguno" : string.Join(",", leida.SinDibujo);
        return Content(leida.GeoJson, CapaGeoJson.TipoDeMedio);
    }
}
