using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tramos.Application;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Contracts;
using Tramos.Contracts.Cuentas;
using Tramos.Domain;
using Tramos.WebAPI.Autorizacion;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del tramo con su contrato: entra un AltaDeTramoRequest, sale un TramoResponse, y en el medio
/// nadie ve la entidad. Cada traducción está escrita a mano, en un solo lugar.
///
/// La autorización, por nivel: todo el controlador pide «Lectura» (niveles 1, 2 y 4), y el alta pide además
/// «AltaYModificacion» (niveles 2 y 4). Una acción con dos [Authorize] tiene que cumplir los dos.
/// </summary>
[ApiController]
[Route("api/tramos")]
[Authorize(Policy = Politicas.Lectura)]
public class TramosController : ControllerBase
{
    private readonly AltaDeTramoHandler _alta;
    private readonly ObtenerTramoPorIdHandler _obtener;
    private readonly IConsultaDeTramos _consulta;
    private readonly IConsultaDeRutas _rutas;
    private readonly IAuthorizationService _autorizacion;

    public TramosController(AltaDeTramoHandler alta, ObtenerTramoPorIdHandler obtener, IConsultaDeTramos consulta,
        IConsultaDeRutas rutas, IAuthorizationService autorizacion)
    {
        _alta = alta;
        _obtener = obtener;
        _consulta = consulta;
        _rutas = rutas;
        _autorizacion = autorizacion;
    }

    /// <summary>
    /// POST /api/tramos: el alta, como en EJ-N3.3. El caso de uso valida, guarda y confirma. La autorización corre
    /// antes que todo eso: a un nivel 1 se le responde 403 sin leer el cuerpo, aunque el tramo fuera inválido.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Politicas.AltaYModificacion)]
    public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
    {
        // Por recurso (ILUSTRATIVO): ¿la ruta del tramo es de la zona de esta cuenta? Un [Authorize] no lo puede
        // responder, porque corre antes de la acción y no conoce la ruta. Primero se lee el recurso, después se
        // pregunta. Si la ruta no existe o el código es inválido, no hay recurso: decide el caso de uso, con su 422.
        var zona = await ZonaDeLaRutaAsync(request.Codigo, ct);
        if (zona is not null)
        {
            var permiso = await _autorizacion.AuthorizeAsync(User, new ZonaDelRecurso(zona.Value), Politicas.MismaZona);
            if (!permiso.Succeeded)
                return Forbid();   // identificado, con el nivel, y sin permiso sobre este recurso: 403
        }

        Guid id;
        try
        {
            id = await _alta.Handle(ACommand(request), ct);
        }
        catch (DomainException ex)
        {
            return Problem(
                title: "El tramo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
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

    private async Task<int?> ZonaDeLaRutaAsync(string? codigo, CancellationToken ct)
    {
        try
        {
            return await _rutas.ZonaDeAsync(CodigoDeTramo.Crear(codigo).Ruta, ct);
        }
        catch (DomainException)
        {
            return null;   // un código inválido no tiene ruta: lo rechaza el caso de uso
        }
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
