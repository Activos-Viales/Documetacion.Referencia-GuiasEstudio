using Scalar.AspNetCore;
using Tramos.Application;
using Tramos.Infrastructure;
using Tramos.WebAPI;
using Tramos.WebAPI.Autenticacion;
using Tramos.WebAPI.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActualDesdeHttp>();
builder.Services.AddAutenticacionDeTramos();
builder.Services.AddScoped<DarDeAltaTramo>();
builder.Services.AddScoped<ConsultarTramos>();
builder.Services.AddScoped<DarDeAltaBacheo>();
builder.Services.AddScoped<ConsultarBacheos>();
builder.Services.AddScoped<CorregirAreaDeBacheo>();
builder.Services.AddScoped<MarcarBacheoReparado>();
builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer<EsquemaBearerTransformer>();
    opciones.AddSchemaTransformer<SuperficieEnumTransformer>();
    opciones.AddSchemaTransformer<EstadoDeBacheoEnumTransformer>();
});

var app = builder.Build();

// Las migraciones al arrancar sólo las activa compose.yaml (BaseDeDatos__AplicarMigraciones=true, R-17).
if (app.Configuration.GetValue("BaseDeDatos:AplicarMigraciones", false))
    await DependencyInjection.AplicarMigracionesAsync(app.Services);

// 401 y 403 sin cuerpo salen como ProblemDetails (R-14).
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapTokensDeDesarrollo();
}

app.MapTramos();
app.MapBacheos();

// Las capas que la WebAPI alcanza por sus referencias. Domain no está referenciado
// directamente: llega a través de Application, porque las referencias son transitivas.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});

app.Run();
