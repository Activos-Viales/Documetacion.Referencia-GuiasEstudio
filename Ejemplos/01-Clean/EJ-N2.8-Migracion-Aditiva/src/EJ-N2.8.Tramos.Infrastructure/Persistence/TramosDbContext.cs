using Microsoft.EntityFrameworkCore;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence;

/// <summary>
/// El contexto de EF Core: las tres entidades del diccionario y dónde se lee su configuración.
/// No dice con qué base trabaja: eso lo decide quien lo registra (las opciones que recibe).
/// </summary>
public class TramosDbContext : DbContext
{
    public TramosDbContext(DbContextOptions<TramosDbContext> options) : base(options) { }

    public DbSet<Zona> Zonas => Set<Zona>();

    public DbSet<Ruta> Rutas => Set<Ruta>();

    public DbSet<Tramo> Tramos => Set<Tramo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Lee todas las clases IEntityTypeConfiguration<T> de este proyecto (carpeta Configurations).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TramosDbContext).Assembly);
    }
}
