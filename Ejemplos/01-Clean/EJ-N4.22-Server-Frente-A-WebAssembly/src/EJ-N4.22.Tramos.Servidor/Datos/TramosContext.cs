using Microsoft.EntityFrameworkCore;

namespace Tramos.Servidor.Datos;

public sealed class Tramo
{
    public int Id { get; set; }
    public required string Codigo { get; set; }
    public required string Ruta { get; set; }
    public decimal KmInicio { get; set; }
    public decimal KmFin { get; set; }
}

public sealed class TramosContext(DbContextOptions<TramosContext> options) : DbContext(options)
{
    public DbSet<Tramo> Tramos => Set<Tramo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var tramo = modelBuilder.Entity<Tramo>();
        tramo.HasIndex(t => t.Codigo).IsUnique();
        tramo.Property(t => t.Codigo).HasMaxLength(10);
        tramo.Property(t => t.Ruta).HasMaxLength(6);
        tramo.Property(t => t.KmInicio).HasPrecision(8, 3);
        tramo.Property(t => t.KmFin).HasPrecision(8, 3);
    }
}
