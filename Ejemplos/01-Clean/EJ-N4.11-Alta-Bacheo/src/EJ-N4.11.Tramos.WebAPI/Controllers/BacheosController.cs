using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeBacheo;
using Tramos.Application.Lectura;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del bacheo. No tiene reglas: traduce el contrato al Command, llama al caso de uso y traduce el
/// rechazo a un 422. El rechazo lleva, además del mensaje, el dato que rompió la regla («dato»), con el nombre que
/// tiene en el JSON del pedido: así el panel puede ponerlo al lado del campo.
/// </summary>
[ApiController]
[Route("api/bacheos")]
public class BacheosController : ControllerBase
{
    private readonly AltaDeBacheoHandler _alta;
    private readonly IConsultaDeBacheos _consulta;

    public BacheosController(AltaDeBacheoHandler alta, IConsultaDeBacheos consulta)
    {
        _alta = alta;
        _consulta = consulta;
    }

    /// <summary>POST /api/bacheos: el alta. 201 con la ubicación; 422 si el centro lo rechaza; 400 si falta un dato.</summary>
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
            // El mismo ProblemDetails que en el alta del tramo, con un campo más: el dato que rompió la regla.
            var rechazo = (ObjectResult)Problem(
                title: "El bacheo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
            if (ex.Dato is not null)
                ((ProblemDetails)rechazo.Value!).Extensions["dato"] = JsonNamingPolicy.CamelCase.ConvertName(ex.Dato);
            return rechazo;
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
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

    private static BacheoResponse AResponse(BacheoDto bacheo) => new(
        bacheo.Id,
        bacheo.Tramo,
        bacheo.ProgresivaKm,
        bacheo.AreaM2,
        bacheo.Estado.ToString());
}
