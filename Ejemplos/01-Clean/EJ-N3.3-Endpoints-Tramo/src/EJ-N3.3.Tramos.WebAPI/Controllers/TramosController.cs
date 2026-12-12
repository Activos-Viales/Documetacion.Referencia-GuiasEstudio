using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeTramo;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// La puerta de entrada HTTP del tramo. No decide ninguna regla ni confirma nada: traduce el pedido al Command,
/// llama al caso de uso (que valida y confirma) y traduce el resultado a un código HTTP.
/// </summary>
[ApiController]                 // valida el cuerpo antes de entrar a la acción: si no cumple, 400 automático
[Route("api/tramos")]
public class TramosController : ControllerBase
{
    private readonly AltaDeTramoHandler _alta;
    private readonly ITramoRepository _repositorio;

    // El contenedor arma el controlador en cada pedido y le pasa lo que pide su constructor.
    public TramosController(AltaDeTramoHandler alta, ITramoRepository repositorio)
    {
        _alta = alta;
        _repositorio = repositorio;
    }

    /// <summary>POST /api/tramos: el alta. 201 con la ubicación del tramo nuevo; 400 si el pedido está mal
    /// formado; 422 si una regla del tramo o del alta lo rechaza.</summary>
    [HttpPost]
    public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
    {
        // Traducir el contrato al Command. Los ! son seguros: [ApiController] ya rechazó el pedido si faltaba la
        // superficie o una progresiva. El código puede faltar: el caso de uso lo exige y responde 422.
        var command = new AltaDeTramoCommand(
            request.Codigo ?? "",
            Enum.Parse<Superficie>(request.Superficie!),
            request.ProgresivaOrigenKm!.Value,
            request.ProgresivaDestinoKm!.Value);

        Guid id;
        try
        {
            id = await _alta.Handle(command, ct);   // el caso de uso valida, guarda y confirma
        }
        catch (DomainException ex)
        {
            // Una regla rechazó el pedido: no es un error del servidor, y quien llama tiene que saber por qué.
            return Problem(
                title: "El tramo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>GET /api/tramos/{id}: la consulta. 200 con el tramo; 404 si no existe.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObtenerPorId(Guid id, CancellationToken ct)
    {
        var tramo = await _repositorio.GetByIdAsync(id, ct);

        // Devuelve la entidad tal cual: es el atajo que T-N3.1.5 revisa con EJ-N3.16 (DTO y su mapeo).
        return tramo is null ? NotFound() : Ok(tramo);
    }
}
