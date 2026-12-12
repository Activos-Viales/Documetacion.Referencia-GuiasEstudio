using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Tramos.Application.Abstractions;
using Tramos.Infrastructure;
using Tramos.Infrastructure.AI;
using Tramos.WebAPI.Identidad;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(EsquemaDeEjemplo.Nombre)
    .AddScheme<AuthenticationSchemeOptions, EsquemaDeEjemplo>(EsquemaDeEjemplo.Nombre, null);
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioDesdeLaIdentidad>();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

// El endpoint conoce el puerto del asistente, no el modelo ni las herramientas.
app.MapPost("/api/asistente/mensajes", async (MensajeDeLaPersona mensaje, IAsistente asistente, CancellationToken ct) =>
        Results.Ok(await asistente.ConversarAsync(mensaje.Texto, mensaje.Adjunto, ct)))
    .RequireAuthorization();

// La segunda petición: sólo el id del pedido (en la ruta) y la decisión.
app.MapPost("/api/asistente/aprobaciones/{id}", async (string id, Decision decision, IAsistente asistente, CancellationToken ct) =>
        await asistente.DecidirAsync(id, decision.Aprobar, ct) is { } respuesta
            ? Results.Ok(respuesta)
            : Results.Problem(title: "No hay un pedido pendiente con ese id", statusCode: 404))
    .RequireAuthorization();

// El inventario, para ver qué quedó guardado. No es una herramienta: lo mira la persona.
app.MapGet("/api/bacheos", async (string tramo, IBacheoRepository bacheos, CancellationToken ct) =>
        Results.Ok((await bacheos.ListarPorTramoAsync(tramo, ct)).Select(b => new
        {
            b.Id, b.CodigoDeTramo, b.ProgresivaKm, b.AreaM2, Estado = b.Estado.ToString(), b.FechaAlta, b.AutorAlta,
        })))
    .RequireAuthorization();

var ia = app.Services.GetRequiredService<IOptions<OpcionesDeIA>>().Value;
app.Logger.LogInformation("Capa de IA: proveedor {Proveedor}, modelo {Modelo}, servidor {Endpoint}",
    ia.Proveedor, ia.Modelo ?? "(ninguno)", ia.Endpoint ?? "(ninguno)");

app.Run();

public sealed record MensajeDeLaPersona(string Texto, string? Adjunto = null);

public sealed record Decision(bool Aprobar);

public partial class Program;
