using Tramos.Application.AltaDeBacheo;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.BajaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Application.ModificacionDeBacheo;
using Tramos.Application.ModificacionDeTramo;
using Tramos.Infrastructure;

// El Program.cs de EJ-N4.20 (la porción A) con los casos de uso del bacheo (la porción B): el alta de EJ-N4.11 y la
// modificación de ID-1. Lo demás no cambia.

// Primera mitad: registrar en el contenedor lo que la aplicación usa.
var builder = WebApplication.CreateBuilder(args);

// La base: la cadena de conexión «Tramos» sale de la configuración (en el sistema, de la variable de entorno
// ConnectionStrings__Tramos; nunca del repositorio). Program.cs no nombra el motor: lo elige AddInfrastructure.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

builder.Services.AddControllers();                 // los controladores, con su validación
builder.Services.AddProblemDetails();              // los errores, en formato ProblemDetails

// La porción A, el tramo (EJ-N4.20).
builder.Services.AddScoped<AltaDeTramoHandler>();
builder.Services.AddScoped<ObtenerTramoPorIdHandler>();
builder.Services.AddScoped<ModificarTramoHandler>();
builder.Services.AddScoped<DarDeBajaTramoHandler>();

// La porción B, el bacheo: el alta (EJ-N4.11) y la modificación (HC-6).
builder.Services.AddScoped<AltaDeBacheoHandler>();
builder.Services.AddScoped<ModificarBacheoHandler>();

// Segunda mitad: armar el pipeline que recorre cada pedido.
var app = builder.Build();

app.UseExceptionHandler();   // una excepción que nadie capturó sale como 500, en ProblemDetails y sin detalles internos
app.UseStatusCodePages();    // un 404 o un 405 sin cuerpo también sale en ProblemDetails

// Las capas que la WebAPI alcanza por sus referencias.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});

app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos

app.Run();
