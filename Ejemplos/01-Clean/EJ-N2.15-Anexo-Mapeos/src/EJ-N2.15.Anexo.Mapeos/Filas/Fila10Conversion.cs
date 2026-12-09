using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila10;

// Conversión · Estado del bacheo como texto · dueño: T-N2.4.2
public enum EstadoDeBacheo
{
    Detectado = 1,
    Reparado = 2,
}

public class Bacheo
{
    public Guid Id { get; set; }
    public decimal AreaM2 { get; set; }
    public EstadoDeBacheo Estado { get; set; }
}

public class Fila10Context : FilaContext
{
    public override string Caso => "Conversión · Estado del bacheo como texto";
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bacheo>().Property(b => b.AreaM2).HasPrecision(7, 2);
        // Sin la conversión, el enum se guarda como número (1, 2), y quien lee la tabla desde QGIS no sabe qué es.
        modelBuilder.Entity<Bacheo>().Property(b => b.Estado).HasConversion<string>().HasMaxLength(20);
    }

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila10Context())
        {
            db.Bacheos.Add(new Bacheo { AreaM2 = 1.80m, Estado = EstadoDeBacheo.Reparado });
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila10Context())
        {
            Console.WriteLine($"   lo que guarda la base: {await Ayuda.EscalarAsync(db, "select \"Estado\" from \"Bacheos\"")}");
            Ayuda.Consulta("Bacheos.Where(b => b.Estado == EstadoDeBacheo.Reparado)", db.Bacheos.Where(b => b.Estado == EstadoDeBacheo.Reparado));
        }
    }
}
