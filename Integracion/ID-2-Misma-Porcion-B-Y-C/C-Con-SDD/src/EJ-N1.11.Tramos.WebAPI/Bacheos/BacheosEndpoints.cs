using Microsoft.AspNetCore.Http.HttpResults;
using Tramos.Application;
using Tramos.Contracts;
using Tramos.WebAPI.Autenticacion;

namespace Tramos.WebAPI;

/// <summary>
/// Puntos de la API de bacheos (R-10). No validan nada: traducen el resultado del caso de uso a la respuesta HTTP (R-02).
/// </summary>
public static class BacheosEndpoints
{
    public const string TituloReglasIncumplidas = "El bacheo no cumple las reglas.";
    public const string TituloNoEncontrado = "No existe un bacheo con ese identificador.";

    public static IEndpointRouteBuilder MapBacheos(this IEndpointRouteBuilder app)
    {
        app.MapPost("/bacheos", DarDeAltaAsync)
            .RequireAuthorization(AutenticacionDeTramos.PuedeCargar)
            .WithName("DarDeAltaBacheo")
            .WithSummary("Da de alta un bacheo sobre un tramo existente (sólo rol carga).")
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        app.MapGet("/bacheos/{id:guid}", ConsultarAsync)
            .RequireAuthorization(AutenticacionDeTramos.PuedeConsultar)
            .WithName("ConsultarBacheo")
            .WithSummary("Consulta un bacheo por su identificador (roles carga y consulta).")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);

        app.MapGet("/tramos/codigo/{codigo}/bacheos", ConsultarDeTramoAsync)
            .RequireAuthorization(AutenticacionDeTramos.PuedeConsultar)
            .WithName("ConsultarBacheosDeTramo")
            .WithSummary("Inventario de bacheos de un tramo, por progresiva ascendente (roles carga y consulta).")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);

        app.MapPut("/bacheos/{id:guid}/area", CorregirAreaAsync)
            .RequireAuthorization(AutenticacionDeTramos.PuedeCargar)
            .WithName("CorregirAreaDeBacheo")
            .WithSummary("Corrige el área de un bacheo, Detectado o Reparado (sólo rol carga).")
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        // Sin cuerpo: ni la fecha de reparación ni el estado los elige el cliente (FR-010, R-16).
        app.MapPost("/bacheos/{id:guid}/reparacion", MarcarReparadoAsync)
            .RequireAuthorization(AutenticacionDeTramos.PuedeCargar)
            .WithName("MarcarBacheoReparado")
            .WithSummary("Marca reparado un bacheo Detectado (sólo rol carga).")
            .ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        return app;
    }

    private static async Task<Results<Created<BacheoRespuesta>, ProblemHttpResult>> DarDeAltaAsync(
        AltaDeBacheoPedido pedido, DarDeAltaBacheo casoDeUso, CancellationToken cancelacion)
    {
        var resultado = await casoDeUso.EjecutarAsync(
            new PedidoDeAltaDeBacheo(pedido.CodigoTramo, pedido.Progresiva, pedido.Area), cancelacion);

        return resultado switch
        {
            ResultadoDeAltaDeBacheo.Aceptado aceptado =>
                TypedResults.Created($"/bacheos/{aceptado.Ficha.Bacheo.Id}", aceptado.Ficha.ARespuesta()),
            ResultadoDeAltaDeBacheo.MalFormado malFormado =>
                TramosEndpoints.Rechazo(StatusCodes.Status400BadRequest, TramosEndpoints.TituloMalFormado, malFormado.Motivos),
            ResultadoDeAltaDeBacheo.ReglasIncumplidas incumplidas =>
                TramosEndpoints.Rechazo(StatusCodes.Status422UnprocessableEntity, TituloReglasIncumplidas, incumplidas.Motivos),
            _ => throw new InvalidOperationException($"Resultado de alta desconocido: {resultado}."),
        };
    }

    private static async Task<Results<Ok<BacheoRespuesta>, ProblemHttpResult>> ConsultarAsync(
        Guid id, ConsultarBacheos consulta, CancellationToken cancelacion) =>
        await consulta.ObtenerAsync(id, cancelacion) is { } ficha
            ? TypedResults.Ok(ficha.ARespuesta())
            : NoEncontrado();

    // El código no se valida acá: un formato inválido también es «no encontrado» (R-13).
    private static async Task<Results<Ok<BacheoRespuesta[]>, ProblemHttpResult>> ConsultarDeTramoAsync(
        string codigo, ConsultarBacheos consulta, CancellationToken cancelacion) =>
        await consulta.ListarDeTramoAsync(codigo, cancelacion) is { } fichas
            ? TypedResults.Ok(fichas.Select(f => f.ARespuesta()).ToArray())
            : TypedResults.Problem(title: "No existe un tramo con ese código.", statusCode: StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<BacheoRespuesta>, ProblemHttpResult>> CorregirAreaAsync(
        Guid id, CorreccionDeAreaPedido pedido, CorregirAreaDeBacheo casoDeUso, CancellationToken cancelacion) =>
        Traducir(await casoDeUso.EjecutarAsync(id, new PedidoDeCorreccionDeArea(pedido.Area), cancelacion));

    private static async Task<Results<Ok<BacheoRespuesta>, ProblemHttpResult>> MarcarReparadoAsync(
        Guid id, MarcarBacheoReparado casoDeUso, CancellationToken cancelacion) =>
        Traducir(await casoDeUso.EjecutarAsync(id, cancelacion));

    private static Results<Ok<BacheoRespuesta>, ProblemHttpResult> Traducir(ResultadoDeModificacionDeBacheo resultado) =>
        resultado switch
        {
            ResultadoDeModificacionDeBacheo.Aceptado aceptado => TypedResults.Ok(aceptado.Ficha.ARespuesta()),
            ResultadoDeModificacionDeBacheo.MalFormado malFormado =>
                TramosEndpoints.Rechazo(StatusCodes.Status400BadRequest, TramosEndpoints.TituloMalFormado, malFormado.Motivos),
            ResultadoDeModificacionDeBacheo.NoEncontrado => NoEncontrado(),
            ResultadoDeModificacionDeBacheo.ReglasIncumplidas incumplidas =>
                TramosEndpoints.Rechazo(StatusCodes.Status422UnprocessableEntity, TituloReglasIncumplidas, incumplidas.Motivos),
            _ => throw new InvalidOperationException($"Resultado de modificación desconocido: {resultado}."),
        };

    private static ProblemHttpResult NoEncontrado() =>
        TypedResults.Problem(title: TituloNoEncontrado, statusCode: StatusCodes.Status404NotFound);
}
