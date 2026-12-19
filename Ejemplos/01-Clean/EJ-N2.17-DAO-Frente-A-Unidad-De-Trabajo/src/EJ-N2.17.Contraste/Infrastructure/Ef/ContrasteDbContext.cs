using Contraste.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Contraste.Infrastructure.Ef;

/// <summary>
/// El contexto de EF Core sobre las mismas tablas que escribe el DAO. No crea ni migra nada: el esquema lo
/// crea Base/esquema.sql. Registra en la consola las órdenes SQL y las transacciones que abre EF; quien necesite
/// leer el registro (la variante INY) pasa el suyo.
/// </summary>
public class ContrasteDbContext(string cadena, Action<string>? registro = null) : DbContext
{
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    /// <summary>Las filas de la función bacheos_de_tramo: una entidad sin clave, que no se sigue ni se guarda.</summary>
    public DbSet<BacheoDeTramo> BacheosDeTramo => Set<BacheoDeTramo>();

    /// <summary>La función escalar area_bacheada_m2, para usarla dentro de una consulta. Fuera de ella no corre.</summary>
    public static decimal AreaBacheadaM2(Guid tramoId) =>
        throw new NotSupportedException("Sólo dentro de una consulta de EF Core.");

    protected override void OnConfiguring(DbContextOptionsBuilder opciones) => opciones
        .UseNpgsql(cadena)
        .LogTo(registro ?? Bitacora.Ef,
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

        // SQL propio. La entidad sin clave no tiene tabla: se lee sólo con FromSql. ToTable con
        // ExcludeFromMigrations es la configuración medida en la fila 14 de EJ-N2.15 para que una migración
        // no le cree una tabla; aquí no hay migraciones, y se deja igual para que el contexto sea el mismo.
        modelo.Entity<BacheoDeTramo>(e =>
        {
            e.HasNoKey();
            e.ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations());
        });
        modelo.HasDbFunction(typeof(ContrasteDbContext).GetMethod(nameof(AreaBacheadaM2), [typeof(Guid)])!)
            .HasName("area_bacheada_m2");
    }
}
