using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Tramos.Infrastructure.Persistencia;

/// <summary>
/// Fábrica de diseño para <c>dotnet-ef</c> (R-17): genera migraciones sin depender del arranque de la WebAPI.
/// La cadena es la de la base de desarrollo de <c>compose.yaml</c>; <c>migrations add</c> no se conecta.
/// </summary>
public sealed class TramosDbContextFactory : IDesignTimeDbContextFactory<TramosDbContext>
{
    public TramosDbContext CreateDbContext(string[] args)
    {
        var opciones = new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=tramos;Username=tramos;Password=tramos") // sólo desarrollo
            .Options;
        return new TramosDbContext(opciones);
    }
}
