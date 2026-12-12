using Tramos.Application;
using Tramos.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// El composition root: el único lugar que junta las capas. Cada capa dice lo suyo y Program.cs sólo las llama.
// La WebAPI nombra Infrastructure sólo acá; ningún otro cliente (el panel) la referencia.
builder.Services.AddApplication();      // los casos de uso, con su ciclo de vida
builder.Services.AddInfrastructure();   // qué implementación recibe cada puerto, con su ciclo de vida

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
