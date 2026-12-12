using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Aislamiento;

/// <summary>
/// El tramo, reducido a lo que el ejemplo necesita: su código y el estado del último relevamiento.
/// </summary>
public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Estado { get; set; } = "";
}

/// <summary>
/// Un bacheo de la jornada en un tramo, reducido a su área.
/// </summary>
public class Bacheo
{
    public Guid Id { get; set; }
    public Guid TramoId { get; set; }
    public decimal AreaM2 { get; set; }
}

/// <summary>
/// El contexto de una sesión. Cada instancia abre su propia conexión: dos instancias son dos sesiones de la base.
/// Registra en la consola, con el nombre de la sesión, sólo los eventos de transacción de EF y las órdenes que fallan.
/// </summary>
public class AislamientoDbContext(string cadena, string sesion) : DbContext
{
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    protected override void OnConfiguring(DbContextOptionsBuilder opciones) => opciones
        .UseNpgsql(cadena)
        .LogTo(mensaje => Console.WriteLine($"    [{sesion} · EF] {mensaje.Trim()}"),
            (evento, _) => evento.Id == RelationalEventId.TransactionStarted.Id
                        || evento.Id == RelationalEventId.TransactionCommitted.Id
                        || evento.Id == RelationalEventId.TransactionRolledBack.Id
                        || evento.Id == RelationalEventId.CommandError.Id,
            DbContextLoggerOptions.SingleLine);

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Tramo>(e =>
        {
            e.ToTable("Tramos");
            e.Property(t => t.Codigo).HasMaxLength(10);
            e.Property(t => t.Estado).HasMaxLength(10);
            e.HasIndex(t => t.Codigo).IsUnique();
        });
        modelo.Entity<Bacheo>(e =>
        {
            e.ToTable("Bacheos");
            e.Property(b => b.AreaM2).HasPrecision(7, 2);
            e.HasOne<Tramo>().WithMany().HasForeignKey(b => b.TramoId);
        });
    }
}
