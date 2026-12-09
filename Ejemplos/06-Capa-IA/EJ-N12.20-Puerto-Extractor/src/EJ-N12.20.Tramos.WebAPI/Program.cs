using Microsoft.Extensions.Options;
using Tramos.Application.Bacheos;
using Tramos.Infrastructure;
using Tramos.Infrastructure.AI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<ProponerBacheoDesdeTexto>();

var app = builder.Build();

// El endpoint conoce el caso de uso, no el modelo.
app.MapPost("/api/bacheos/propuesta-desde-texto", async (PedidoDeTexto pedido, ProponerBacheoDesdeTexto casoDeUso, CancellationToken ct) =>
    await casoDeUso.EjecutarAsync(pedido.Texto, ct) switch
    {
        ResultadoDeLaPropuesta.Lista lista => Results.Ok(lista),
        ResultadoDeLaPropuesta.Faltan faltan => Results.Problem(
            title: "Faltan datos", detail: $"Falta: {string.Join(", ", faltan.Datos)}.", statusCode: 422,
            extensions: new Dictionary<string, object?> { ["faltan"] = faltan.Datos }),
        ResultadoDeLaPropuesta.Rechazada rechazada => Results.Problem(
            title: "La propuesta no cumple las reglas", detail: rechazada.Motivo, statusCode: 422),
        _ => Results.Problem(
            title: "No se pudo interpretar el pedido", detail: "Cargalo con el formulario de alta.", statusCode: 422),
    });

var ia = app.Services.GetRequiredService<IOptions<OpcionesDeIA>>().Value;
app.Logger.LogInformation("Capa de IA: proveedor {Proveedor}, modelo {Modelo}, servidor {Endpoint}",
    ia.Proveedor, ia.Modelo ?? "(ninguno)", ia.Endpoint ?? "(ninguno)");

app.Run();

public sealed record PedidoDeTexto(string Texto);

public partial class Program;
