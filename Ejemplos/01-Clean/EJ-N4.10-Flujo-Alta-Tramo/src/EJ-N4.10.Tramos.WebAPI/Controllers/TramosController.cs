using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del tramo con su contrato: entra un AltaDeTramoRequest, sale un TramoResponse, y en el medio
/// nadie ve la entidad. Cada traducción está escrita a mano, en un solo lugar.
/// </summary>
[ApiController]
[Route("api/tramos")]
public class TramosController : ControllerBase
{
    private readonly AltaDeTramoHandler _alta;
    private readonly ObtenerTramoPorIdHandler _obtener;
    private readonly IConsultaDeTramos _consulta;

    public TramosController(AltaDeTramoHandler alta, ObtenerTramoPorIdHandler obtener, IConsultaDeTramos consulta)
    {
        _alta = alta;
        _obtener = obtener;
        _consulta = consulta;
    }

    /// <summary>POST /api/tramos: el alta, como en EJ-N3.3. El caso de uso valida, guarda y confirma.</summary>
    [HttpPost]
    public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
    {
        Guid id;
        try
        {
            id = await _alta.Handle(ACommand(request), ct);
        }
        catch (DomainException ex) when (ex.Campo is null)
        {
            return Problem(
                title: "El tramo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }
        catch (DomainException ex)
        {
            // La regla dice qué dato rompió: el rechazo lo publica en «errors», bajo el nombre del campo del pedido,
            // con la misma forma que el 400 de la validación del contrato. Así quien llama (el panel) pone el mensaje
            // al lado del campo, sin leer el texto para adivinarlo.
            var errores = new ModelStateDictionary();
            errores.AddModelError(ex.Campo!, ex.Message);
            return ValidationProblem(
                title: "El tramo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity,
                modelStateDictionary: errores);
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>GET /api/tramos/{id}: un tramo. La entidad se convierte en Application (TramoDto.From) y aquí, en Response.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TramoResponse>> ObtenerPorId(Guid id, CancellationToken ct)
    {
        var tramo = await _obtener.Handle(new ObtenerTramoPorIdQuery(id), ct);
        return tramo is null ? NotFound() : Ok(AResponse(tramo));
    }

    /// <summary>GET /api/tramos?ruta=RN9999: los tramos de una ruta, proyectados en la consulta.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TramoResponse>>> DeLaRuta([FromQuery] string ruta, CancellationToken ct)
    {
        var tramos = await _consulta.DeLaRutaAsync(ruta, ct);
        return Ok(tramos.Select(AResponse).ToList());
    }

    // Entrada: del contrato al Command. Quien llama decide estos cuatro datos; el Id lo pone el sistema.
    // El código puede faltar: el caso de uso lo exige y responde 422.
    private static AltaDeTramoCommand ACommand(AltaDeTramoRequest request) => new(
        request.Codigo ?? "",
        Enum.Parse<Superficie>(request.Superficie!),
        request.ProgresivaOrigenKm!.Value,
        request.ProgresivaDestinoKm!.Value);

    // Salida: del modelo de lectura al contrato. Aquí se decide, campo por campo, qué se publica.
    private static TramoResponse AResponse(TramoDto tramo) => new(
        tramo.Id,
        tramo.Codigo,
        tramo.Superficie.ToString(),
        tramo.ProgresivaOrigenKm,
        tramo.ProgresivaDestinoKm);
}
