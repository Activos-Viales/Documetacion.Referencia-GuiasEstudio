// EJ-N3.16 · La API del tramo con su contrato de salida (T-N3.1.5): Request y Response, mapeo a mano y proyección.
// Es el Program.cs de EJ-N3.3 con dos registros más: la consulta por Id y la consulta por ruta.
using Tramos.Application;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Infrastructure;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;

var builder = WebApplication.CreateBuilder(args);

var cadena = builder.Configuration.GetConnectionString("Tramos")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión «Tramos». Se da con la variable de entorno ConnectionStrings__Tramos.");

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddInfrastructure(cadena);                      // EJ-N2.7
builder.Services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>(); // EJ-N3.3
builder.Services.AddScoped<AltaDeTramoHandler>();                // EJ-N1.13
builder.Services.AddScoped<ObtenerTramoPorIdHandler>();          // nuevo: la consulta por Id
builder.Services.AddScoped<IConsultaDeTramos, ConsultaDeTramos>(); // nuevo: la consulta por ruta, proyectada

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();

app.Run();
