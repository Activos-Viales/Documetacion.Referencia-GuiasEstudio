using Microsoft.AspNetCore.Mvc;
using Tramos.Application.Lectura;
using Tramos.Contracts;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// Propio de ID-1 (I4, HC-8): la fecha y el autor del alta y de la última modificación, del tramo y del bacheo. Con
/// sesión y con cualquier nivel que lea («Lectura», por PoliticasDeLaMatriz); sin sesión, 401. Es aparte de
/// TramoResponse y BacheoResponse porque el autor es un dato personal: no va en las respuestas que se publican.
/// </summary>
[ApiController]
[Route("api")]
public class TrazabilidadController : ControllerBase
{
    private readonly IConsultaDeTrazabilidad _consulta;

    public TrazabilidadController(IConsultaDeTrazabilidad consulta) => _consulta = consulta;

    [HttpGet("tramos/{id:guid}/trazabilidad")]
    public async Task<ActionResult<TrazabilidadResponse>> DelTramo(Guid id, CancellationToken ct) =>
        Responder(await _consulta.DelTramoAsync(id, ct));

    [HttpGet("bacheos/{id:guid}/trazabilidad")]
    public async Task<ActionResult<TrazabilidadResponse>> DelBacheo(Guid id, CancellationToken ct) =>
        Responder(await _consulta.DelBacheoAsync(id, ct));

    private ActionResult<TrazabilidadResponse> Responder(TrazabilidadDto? t) =>
        t is null
            ? NotFound()
            : new TrazabilidadResponse(t.FechaDeAlta, t.AutorDelAlta, t.FechaDeModificacion, t.AutorDeLaModificacion);
}
