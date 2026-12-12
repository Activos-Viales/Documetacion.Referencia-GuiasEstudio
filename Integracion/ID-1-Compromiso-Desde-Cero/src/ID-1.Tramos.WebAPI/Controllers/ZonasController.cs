using Microsoft.AspNetCore.Mvc;
using Tramos.Application.Lectura;
using Tramos.Contracts;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// Propio de ID-1 (I5, HC-1): la consulta de zonas y rutas. Sólo lectura, con sesión y con cualquier nivel que lea
/// («Lectura», por PoliticasDeLaMatriz, como todo GET); sin sesión, 401. No publica alta, cambio ni baja: en esta
/// versión zonas y rutas los trae la semilla, y la matriz del caso dice «No existe (405)» para esas operaciones. Como
/// las direcciones existen para leer, un POST, un PUT o un DELETE sobre ellas da 405.
/// </summary>
[ApiController]
[Route("api")]
public class ZonasController : ControllerBase
{
    private readonly IConsultaDeZonas _consulta;

    public ZonasController(IConsultaDeZonas consulta) => _consulta = consulta;

    [HttpGet("zonas")]
    public async Task<IEnumerable<ZonaResponse>> Zonas(CancellationToken ct) =>
        (await _consulta.ZonasAsync(ct)).Select(z => new ZonaResponse(z.Numero, z.Nombre));

    [HttpGet("zonas/{numero:int}")]
    public async Task<ActionResult<ZonaResponse>> Zona(int numero, CancellationToken ct) =>
        await _consulta.ZonaAsync(numero, ct) is { } z ? new ZonaResponse(z.Numero, z.Nombre) : NotFound();

    [HttpGet("zonas/{numero:int}/rutas")]
    public async Task<ActionResult<IEnumerable<RutaResponse>>> RutasDeLaZona(int numero, CancellationToken ct) =>
        await _consulta.RutasDeLaZonaAsync(numero, ct) is { } rutas ? Ok(rutas.Select(Respuesta)) : NotFound();

    [HttpGet("rutas")]
    public async Task<IEnumerable<RutaResponse>> Rutas(CancellationToken ct) =>
        (await _consulta.RutasAsync(ct)).Select(Respuesta);

    [HttpGet("rutas/{codigo}")]
    public async Task<ActionResult<RutaResponse>> Ruta(string codigo, CancellationToken ct) =>
        await _consulta.RutaAsync(codigo, ct) is { } r ? Respuesta(r) : NotFound();

    private static RutaResponse Respuesta(RutaDto r) => new(r.Codigo, r.Nombre, r.Zona);
}
