using Contraste.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Contraste.Infrastructure.Ef;

/// <summary>
/// El contexto de EF Core sobre las mismas tablas que escribe el DAO. No crea ni migra nada: el esquema lo
/// crea Base/esquema.sql. Registra en la consola las órdenes SQL y las transacciones que abre EF.
/// </summary>
public class ContrasteDbContext(string cadena) : DbContext
{
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    protected override void OnConfiguring(DbContextOptionsBuilder opciones) => opciones
        .UseNpgsql(cadena)
        .LogTo(Bitacora.Ef,
            (evento, _) => evento.Id == RelationalEventId.TransactionStarted.Id
                        || evento.Id == RelationalEventId.TransactionCommitted.Id
                        || evento.Id == RelationalEventId.TransactionRolledBack.Id
                        || evento.Id == RelationalEventId.CommandExecuted.Id
                        || evento.Id == RelationalEventId.CommandError.Id,
            DbContextLoggerOptions.SingleLine);

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Tramo>(e =>
        {
            e.ToTable("Tramos");
            e.Property(t => t.Codigo).HasMaxLength(10);
            e.Property(t => t.RutaCodigo).HasMaxLength(6);
            e.Property(t => t.ProgresivaOrigenKm).HasPrecision(9, 3);
            e.Property(t => t.ProgresivaDestinoKm).HasPrecision(9, 3);
            e.HasIndex(t => t.Codigo).IsUnique();
        });
        modelo.Entity<Bacheo>(e =>
        {
            e.ToTable("Bacheos");
            e.Property(b => b.ProgresivaKm).HasPrecision(9, 3);
            e.Property(b => b.AreaM2).HasPrecision(7, 2);
            e.HasOne<Tramo>().WithMany().HasForeignKey(b => b.TramoId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
