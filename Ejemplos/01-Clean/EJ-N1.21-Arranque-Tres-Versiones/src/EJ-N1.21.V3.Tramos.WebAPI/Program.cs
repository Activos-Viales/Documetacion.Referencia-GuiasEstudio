// EJ-N1.21, versión 3: por capa. Cada proyecto registra lo suyo con su Add…;
// Program.cs sólo los compone y sigue siendo el único que nombra Infrastructure.
using Tramos.Application;
using Tramos.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Primera mitad: registrar, una línea por capa.
string[] rutas = builder.Configuration.GetSection("Rutas:Conocidas").Get<string[]>() ?? [];
builder.Services.AddApplication();
builder.Services.AddInfrastructure(rutas);

var app = builder.Build();

// Segunda mitad: lo que recorre cada pedido.
app.MapPost("/tramos", (AltaDeTramoRequest pedido, AltaDeTramo alta) =>
{
    var resultado = alta.Ejecutar(pedido);
    return resultado.Tramo is not null
        ? Results.Created($"/tramos/{resultado.Tramo.Codigo}", resultado.Tramo)
        : Results.UnprocessableEntity(new { error = resultado.Error });
});

app.MapGet("/tramos", (ConsultaDeTramos consulta) => consulta.Todos());

app.Run();
