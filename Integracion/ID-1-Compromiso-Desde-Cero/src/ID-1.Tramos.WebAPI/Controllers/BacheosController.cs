using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeBacheo;
using Tramos.Application.Lectura;
using Tramos.Application.ModificacionDeBacheo;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del bacheo: el de EJ-N4.11 (alta y consulta, HC-5) más la modificación (HC-6), que suma ID-1.
/// No tiene reglas: traduce el contrato al Command, llama al caso de uso y traduce el rechazo a un 422, con el dato
/// que rompió la regla («dato») con el nombre que tiene en el JSON del pedido.
/// </summary>
[ApiController]
[Route("api/bacheos")]
public class BacheosController : ControllerBase
{
    private readonly AltaDeBacheoHandler _alta;
    private readonly ModificarBacheoHandler _modificar;
    private readonly IConsultaDeBacheos _consulta;

    public BacheosController(AltaDeBacheoHandler alta, ModificarBacheoHandler modificar, IConsultaDeBacheos consulta)
    {
        _alta = alta;
        _modificar = modificar;
        _consulta = consulta;
    }

    /// <summary>POST /api/bacheos: el alta (HC-5). 201 con la ubicación; 422 si el centro lo rechaza; 400 si falta un dato.</summary>
    [HttpPost]
    public async Task<IActionResult> Alta(AltaDeBacheoRequest request, CancellationToken ct)
    {
        Guid id;
        try
        {
            id = await _alta.Handle(
                new AltaDeBacheoCommand(request.Tramo!, request.ProgresivaKm!.Value, request.AreaM2!.Value), ct);
        }
        catch (DomainException ex)
        {
            return Rechazo("El bacheo no cumple una regla del alta.", ex);
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>
    /// PUT /api/bacheos/{id}/area: corregir el área (HC-6). 204 si se guardó; 404 si el bacheo no existe; 422 si el
    /// área rompe una regla del diccionario; 400 si falta el área. Vale también para un bacheo ya reparado.
    /// </summary>
    [HttpPut("{id:guid}/area")]
    public async Task<IActionResult> CorregirArea(Guid id, CorreccionDeAreaRequest request, CancellationToken ct)
    {
        try
        {
            var existe = await _modificar.Handle(new CorregirAreaDeBacheoCommand(id, request.AreaM2!.Value), ct);
            return existe ? NoContent() : NotFound();
        }
        catch (DomainException ex)
        {
            return Rechazo("El bacheo no cumple una regla de la modificación.", ex);
        }
    }

    /// <summary>
    /// POST /api/bacheos/{id}/reparacion: marcar reparado (HC-6). 204 si pasó a reparado; 404 si no existe; 422 si ya
    /// estaba reparado. Es POST y no PUT porque no se repite sin efecto: la segunda vez la rechaza el dominio.
    /// </summary>
    [HttpPost("{id:guid}/reparacion")]
    public async Task<IActionResult> MarcarReparado(Guid id, CancellationToken ct)
    {
        try
        {
            var existe = await _modificar.Handle(new MarcarBacheoReparadoCommand(id), ct);
            return existe ? NoContent() : NotFound();
        }
        catch (DomainException ex)
        {
            return Rechazo("El bacheo no cumple una regla de la modificación.", ex);
        }
    }

    /// <summary>GET /api/bacheos/{id}: un bacheo, o 404.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BacheoResponse>> ObtenerPorId(Guid id, CancellationToken ct)
    {
        var bacheo = await _consulta.PorIdAsync(id, ct);
        return bacheo is null ? NotFound() : Ok(AResponse(bacheo));
    }

    /// <summary>GET /api/bacheos: todos, por tramo y progresiva.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BacheoResponse>>> Todos(CancellationToken ct)
    {
        var bacheos = await _consulta.TodosAsync(ct);
        return Ok(bacheos.Select(AResponse).ToList());
    }

    /// <summary>El 422 de siempre (el mismo que el del tramo en EJ-N4.20), con el dato que rompió la regla.</summary>
    private ObjectResult Rechazo(string titulo, DomainException ex)
    {
        var rechazo = (ObjectResult)Problem(title: titulo, detail: ex.Message, statusCode: StatusCodes.Status422UnprocessableEntity);
        if (ex.Dato is not null)
            ((ProblemDetails)rechazo.Value!).Extensions["dato"] = JsonNamingPolicy.CamelCase.ConvertName(ex.Dato);
        return rechazo;
    }

    private static BacheoResponse AResponse(BacheoDto bacheo) => new(
        bacheo.Id,
        bacheo.Tramo,
        bacheo.ProgresivaKm,
        bacheo.AreaM2,
        bacheo.Estado.ToString());
}
