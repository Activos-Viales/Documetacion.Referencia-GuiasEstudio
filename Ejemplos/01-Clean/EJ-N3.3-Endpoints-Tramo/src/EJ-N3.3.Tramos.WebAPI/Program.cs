// EJ-N3.3 · La API del tramo con controladores (T-N3.1.2) y sus códigos de respuesta (T-N3.1.3).
// Primera mitad: registrar en el contenedor lo que la aplicación usa. Segunda mitad: armar el pipeline.
using Tramos.Application;
using Tramos.Application.AltaDeTramo;
using Tramos.Infrastructure;
using Tramos.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// La cadena de conexión no está en el repositorio: llega por configuración, con la variable de entorno
// ConnectionStrings__Tramos (la clave «ConnectionStrings:Tramos»).
var cadena = builder.Configuration.GetConnectionString("Tramos")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión «Tramos». Se da con la variable de entorno ConnectionStrings__Tramos.");

builder.Services.AddControllers();                               // los controladores, con su validación
builder.Services.AddProblemDetails();                            // los errores, en formato ProblemDetails
builder.Services.AddInfrastructure(cadena);                      // EJ-N2.7: el contexto, con PostgreSQL, y el repositorio
builder.Services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>(); // quien confirma los cambios del pedido
builder.Services.AddScoped<AltaDeTramoHandler>();                // EJ-N1.13: el caso de uso, tal cual

var app = builder.Build();

app.UseExceptionHandler();   // una excepción que nadie capturó sale como 500, en ProblemDetails y sin detalles internos
app.UseStatusCodePages();    // un 404 o un 405 sin cuerpo también sale en ProblemDetails
app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos

app.Run();
