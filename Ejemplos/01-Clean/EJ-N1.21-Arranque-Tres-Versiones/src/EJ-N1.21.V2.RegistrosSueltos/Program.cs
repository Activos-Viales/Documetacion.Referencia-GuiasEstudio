// EJ-N1.21, versión 2: con registros sueltos. Program.cs ya no llama a new para las piezas
// del alta: le dice al contenedor qué entregar, y el contenedor las crea cuando alguien las pide.
var builder = WebApplication.CreateBuilder(args);

// Primera mitad: registrar.
string[] rutas = builder.Configuration.GetSection("Rutas:Conocidas").Get<string[]>() ?? [];
builder.Services.AddSingleton(new RutasConocidas(rutas));   // por instancia: ya viene creada
builder.Services.AddSingleton<TramosEnMemoria>();            // por tipo: una sola, para toda la aplicación
builder.Services.AddScoped<AltaDeTramo>();                   // por tipo: una por pedido
builder.Services.AddScoped<ConsultaDeTramos>();

var app = builder.Build();

// Segunda mitad: lo que recorre cada pedido. Los parámetros que son servicios registrados
// los entrega el contenedor; el pedido (el JSON) llega del cuerpo.
app.MapPost("/tramos", (AltaDeTramoRequest pedido, AltaDeTramo alta) =>
    Respuestas.DelAlta(alta.Ejecutar(pedido)));

app.MapGet("/tramos", (ConsultaDeTramos consulta) => consulta.Todos());

app.Run();
