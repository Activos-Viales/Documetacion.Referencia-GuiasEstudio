using Microsoft.EntityFrameworkCore;
using Anexo.Mapeos.Fila14;

namespace Anexo.Mapeos.Fallas;

/// <summary>
/// Prueba de T-N2.7.6: la fila 14 con sólo HasNoKey(), sin la configuración que deja la entidad
/// fuera de la migración. No es una fila del anexo y no tiene migración: se pide una con
/// «dotnet ef migrations add» para leer qué genera, y se borra (SALIDA.md).
/// </summary>
public class FallaEntidadSinClaveContext : FilaContext
{
    public override string Caso => "Entidad sin clave con sólo HasNoKey()";
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();
    public DbSet<BacheoDeTramo> BacheosDeTramo => Set<BacheoDeTramo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<Bacheo>().Property(b => b.InicioKm).HasPrecision(9, 3);
        modelBuilder.Entity<Bacheo>().Property(b => b.AreaM2).HasPrecision(7, 2);
        modelBuilder.Entity<Tramo>().HasMany(t => t.Bacheos).WithOne().HasForeignKey(b => b.TramoId);

        modelBuilder.Entity<BacheoDeTramo>().HasNoKey(); // nada más
        modelBuilder.Entity<BacheoDeTramo>().Property(b => b.InicioKm).HasPrecision(9, 3);
        modelBuilder.Entity<BacheoDeTramo>().Property(b => b.AreaM2).HasPrecision(7, 2);
    }
}
