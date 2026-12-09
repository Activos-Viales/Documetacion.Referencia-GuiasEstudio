using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.BajaDeTramo;
using Tramos.Application.ModificacionDeTramo;
using Tramos.Application.Lectura;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del tramo con su contrato: entra un AltaDeTramoRequest, sale un TramoResponse, y en el medio
/// nadie ve la entidad. Cada traducción está escrita a mano, en un solo lugar.
/// Para el ABM del panel suma la página de la lista, la modificación y la baja. Ninguna acción decide una regla:
/// el rechazo del centro sale como 422, con el dato que rompió la regla («dato») cuando la regla es de un dato.
/// </summary>
[ApiController]
[Route("api/tramos")]
public class TramosController : ControllerBase
{
    /// <summary>Los tamaños de página que acepta la lista.</summary>
    public static readonly int[] Tamanos = [10, 25, 50];

    private readonly AltaDeTramoHandler _alta;
    private readonly ObtenerTramoPorIdHandler _obtener;
    private readonly IConsultaDeTramos _consulta;
    private readonly ModificarTramoHandler _modificar;
    private readonly DarDeBajaTramoHandler _baja;

    public TramosController(
        AltaDeTramoHandler alta,
        ObtenerTramoPorIdHandler obtener,
        IConsultaDeTramos consulta,
        ModificarTramoHandler modificar,
        DarDeBajaTramoHandler baja)
    {
        _alta = alta;
        _obtener = obtener;
        _consulta = consulta;
        _modificar = modificar;
        _baja = baja;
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
        catch (DomainException ex)
        {
            return Rechazo("El tramo no cumple una regla del alta.", ex);
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>PUT /api/tramos/{id}: la modificación (HC-4). 204 si se guardó; 404 si no existe; 422 o 400 si no.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Modificar(Guid id, ModificacionDeTramoRequest request, CancellationToken ct)
    {
        try
        {
            var existe = await _modificar.Handle(new ModificarTramoCommand(
                id,
                Enum.Parse<Superficie>(request.Superficie!),
                request.ProgresivaOrigenKm!.Value,
                request.ProgresivaDestinoKm!.Value), ct);
            return existe ? NoContent() : NotFound();
        }
        catch (DomainException ex)
        {
            return Rechazo("El tramo no cumple una regla de la modificación.", ex);
        }
    }

    /// <summary>DELETE /api/tramos/{id}: la baja. 204 si se dio de baja; 404 si no existe; 422 si tiene bacheos.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DarDeBaja(Guid id, CancellationToken ct)
    {
        try
        {
            return await _baja.Handle(new DarDeBajaTramoCommand(id), ct) ? NoContent() : NotFound();
        }
        catch (DomainException ex)
        {
            return Rechazo("El tramo no se puede dar de baja.", ex);
        }
    }

    /// <summary>
    /// GET /api/tramos/pagina?q=&amp;orden=&amp;page=&amp;size=: una página de la lista de todos los tramos, con los
    /// mismos nombres que la dirección del panel. orden: codigo (por omisión), -codigo, origen o -origen; page desde 1;
    /// size 10, 25 o 50.
    /// Un valor que no está en esas listas es un pedido mal formado: 400.
    /// </summary>
    [HttpGet("pagina")]
    public async Task<ActionResult<PaginaDeTramosResponse>> Pagina(
        [FromQuery] string? q, [FromQuery] string? orden, [FromQuery] int page = 1, [FromQuery] int size = 10,
        CancellationToken ct = default)
    {
        OrdenDeTramos? elegido = (orden ?? "codigo") switch
        {
            "codigo" => OrdenDeTramos.CodigoAscendente,
            "-codigo" => OrdenDeTramos.CodigoDescendente,
            "origen" => OrdenDeTramos.OrigenAscendente,
            "-origen" => OrdenDeTramos.OrigenDescendente,
            _ => null,
        };
        if (elegido is null)
            ModelState.AddModelError(nameof(orden), "El orden es codigo, -codigo, origen o -origen.");
        if (page < 1)
            ModelState.AddModelError(nameof(page), "La página empieza en 1.");
        if (!Tamanos.Contains(size))
            ModelState.AddModelError(nameof(size), "El tamaño de página es 10, 25 o 50.");
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var resultado = await _consulta.PaginaAsync(new ConsultaDeLaLista(q, elegido!.Value, page, size), ct);
        return Ok(new PaginaDeTramosResponse(resultado.Tramos.Select(AResponse).ToList(), resultado.Total, page, size));
    }

    /// <summary>El 422 de siempre, con el dato que rompió la regla, si la regla es de un dato, con su nombre en el JSON.</summary>
    private ObjectResult Rechazo(string titulo, DomainException ex)
    {
        var rechazo = (ObjectResult)Problem(title: titulo, detail: ex.Message, statusCode: StatusCodes.Status422UnprocessableEntity);
        if (ex.Dato is not null)
            ((ProblemDetails)rechazo.Value!).Extensions["dato"] = JsonNamingPolicy.CamelCase.ConvertName(ex.Dato);
        return rechazo;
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
