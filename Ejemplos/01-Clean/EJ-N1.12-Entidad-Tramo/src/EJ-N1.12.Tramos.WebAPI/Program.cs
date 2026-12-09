var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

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
