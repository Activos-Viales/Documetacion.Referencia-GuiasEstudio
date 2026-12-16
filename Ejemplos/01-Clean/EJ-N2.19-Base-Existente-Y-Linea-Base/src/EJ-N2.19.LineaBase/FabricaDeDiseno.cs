using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LineaBase.Datos;

// dotnet ef arranca este proyecto para crear el contexto (migrations add, database update). El contexto del
// scaffold no tiene OnConfiguring: la cadena sale de la misma variable de entorno que usa el programa.
public sealed class FabricaDeDiseno : IDesignTimeDbContextFactory<TramosContext>
{
    public TramosContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<TramosContext>()
            .UseNpgsql(Environment.GetEnvironmentVariable("ConnectionStrings__Tramos")
                ?? throw new InvalidOperationException("Falta la variable de entorno ConnectionStrings__Tramos."))
            .Options);
}
