using Microsoft.AspNetCore.Http.HttpResults;
using Tramos.Application;
using Tramos.Contracts;
using Tramos.Domain;
using Tramos.WebAPI.Autenticacion;

namespace Tramos.WebAPI;

/// <summary>
/// Puntos de la API de tramos. No validan nada: traducen el resultado del caso de uso a la respuesta HTTP (R-03).
/// </summary>
public static class TramosEndpoints
{
    public const string TituloMalFormado = "El pedido está mal formado.";
    public const string TituloReglasIncumplidas = "El tramo no cumple las reglas del alta.";

    public static IEndpointRouteBuilder MapTramos(this IEndpointRouteBuilder app)
    {
        app.MapPost("/tramos", DarDeAltaAsync)
            .RequireAuthorization(AutenticacionDeTramos.PuedeCargar)
            .WithName("DarDeAltaTramo")
            .WithSummary("Da de alta un tramo de una ruta (sólo rol carga).")
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        app.MapGet("/tramos/{id:guid}", ConsultarAsync)
            .RequireAuthorization(AutenticacionDeTramos.PuedeConsultar)
            .WithName("ConsultarTramo")
            .WithSummary("Consulta un tramo por su identificador (roles carga y consulta).")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);

        app.MapGet("/tramos/codigo/{codigo}", ConsultarPorCodigoAsync)
            .RequireAuthorization(AutenticacionDeTramos.PuedeConsultar)
            .WithName("ConsultarTramoPorCodigo")
            .WithSummary("Consulta un tramo por su código (roles carga y consulta).")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);

        app.MapGet("/rutas/{codigoRuta}/tramos", ConsultarDeRutaAsync)
            .RequireAuthorization(AutenticacionDeTramos.PuedeConsultar)
            .WithName("ConsultarTramosDeRuta")
            .WithSummary("Lista los tramos de una ruta por progresiva de origen ascendente (roles carga y consulta).")
            .Produces(StatusCodes.Status401Unauthorized);

        return app;
    }

    private static async Task<Results<Ok<TramoRespuesta>, ProblemHttpResult>> ConsultarAsync(
        Guid id, ConsultarTramos consulta, CancellationToken cancelacion) =>
        await consulta.ObtenerAsync(id, cancelacion) is { } tramo
            ? TypedResults.Ok(tramo.ARespuesta())
            : TypedResults.Problem(title: "No existe un tramo con ese identificador.", statusCode: StatusCodes.Status404NotFound);

    // El código no se valida acá: un formato inválido también es «no encontrado» (R-24).
    private static async Task<Results<Ok<TramoRespuesta>, ProblemHttpResult>> ConsultarPorCodigoAsync(
        string codigo, ConsultarTramos consulta, CancellationToken cancelacion) =>
        await consulta.ObtenerPorCodigoAsync(codigo, cancelacion) is { } tramo
            ? TypedResults.Ok(tramo.ARespuesta())
            : TypedResults.Problem(title: "No existe un tramo con ese código.", statusCode: StatusCodes.Status404NotFound);

    private static async Task<Ok<TramoRespuesta[]>> ConsultarDeRutaAsync(
        string codigoRuta, ConsultarTramos consulta, CancellationToken cancelacion) =>
        TypedResults.Ok((await consulta.ListarDeRutaAsync(codigoRuta, cancelacion)).Select(t => t.ARespuesta()).ToArray());

    private static async Task<Results<Created<TramoRespuesta>, ProblemHttpResult>> DarDeAltaAsync(
        AltaDeTramoPedido pedido, DarDeAltaTramo casoDeUso, CancellationToken cancelacion)
    {
        var resultado = await casoDeUso.EjecutarAsync(
            new PedidoDeAlta(pedido.Codigo, pedido.Superficie, pedido.ProgresivaInicial, pedido.ProgresivaFinal),
            cancelacion);

        return resultado switch
        {
            ResultadoDeAlta.Aceptado aceptado =>
                TypedResults.Created($"/tramos/{aceptado.Tramo.Id}", aceptado.Tramo.ARespuesta()),
            ResultadoDeAlta.MalFormado malFormado =>
                Rechazo(StatusCodes.Status400BadRequest, TituloMalFormado, malFormado.Motivos),
            ResultadoDeAlta.ReglasIncumplidas incumplidas =>
                Rechazo(StatusCodes.Status422UnprocessableEntity, TituloReglasIncumplidas, incumplidas.Motivos),
            _ => throw new InvalidOperationException($"Resultado de alta desconocido: {resultado}."),
        };
    }

    /// <summary>ValidationProblemDetails con los motivos agrupados por campo (R-14).</summary>
    internal static ProblemHttpResult Rechazo(int estado, string titulo, IEnumerable<MotivoDeRechazo> motivos) =>
        TypedResults.Problem(new HttpValidationProblemDetails(
            motivos.GroupBy(m => m.Campo).ToDictionary(g => g.Key, g => g.Select(m => m.Mensaje).ToArray()))
        {
            Status = estado,
            Title = titulo,
        });
}
