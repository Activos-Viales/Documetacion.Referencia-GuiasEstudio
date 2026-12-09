using AltaDeTramo.Models;
using Microsoft.EntityFrameworkCore;

namespace AltaDeTramo.Data;

/// <summary>
/// El acceso a datos (DAL): el contexto de EF Core con las clases de Models, que son las tablas.
/// </summary>
public class TramosContext(DbContextOptions<TramosContext> options) : DbContext(options)
{
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Ruta> Rutas => Set<Ruta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ruta>().HasKey(r => r.Codigo);
        modelBuilder.Entity<Tramo>().HasIndex(t => t.Codigo).IsUnique();
        modelBuilder.Entity<Tramo>()
            .HasOne<Ruta>().WithMany().HasForeignKey(t => t.RutaCodigo).OnDelete(DeleteBehavior.Restrict);
    }
}
