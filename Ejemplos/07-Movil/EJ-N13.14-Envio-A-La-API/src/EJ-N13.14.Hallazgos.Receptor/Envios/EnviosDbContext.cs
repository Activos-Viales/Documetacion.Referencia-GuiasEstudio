using Microsoft.EntityFrameworkCore;

namespace Hallazgos.Receptor.Envios;

/// <summary>Un envío que llegó: una fila por clave de idempotencia.</summary>
public class EnvioRecibido
{
    public int Id { get; set; }
    public required string Clave { get; set; }
    public required string Ruta { get; set; }
    public required string Autor { get; set; }
    public required string Cuerpo { get; set; }
    public DateTimeOffset RecibidoEl { get; set; }
}

public class EnviosDbContext(DbContextOptions<EnviosDbContext> opciones) : DbContext(opciones)
{
    public DbSet<EnvioRecibido> Envios => Set<EnvioRecibido>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        var envio = modelo.Entity<EnvioRecibido>();
        envio.ToTable("Envios");
        envio.HasKey(e => e.Id);
        envio.Property(e => e.Clave).HasMaxLength(100);
        envio.Property(e => e.Ruta).HasMaxLength(100);
        envio.Property(e => e.Autor).HasMaxLength(200);
        // La clave no se repite, y no lo garantiza el código: lo garantiza la base.
        envio.HasIndex(e => e.Clave).IsUnique();
    }
}
