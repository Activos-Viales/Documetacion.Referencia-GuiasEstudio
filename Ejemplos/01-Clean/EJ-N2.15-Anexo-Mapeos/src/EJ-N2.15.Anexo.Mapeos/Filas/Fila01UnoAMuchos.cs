using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila01;

// Uno a muchos · Tramo y sus bacheos · dueño: T-N2.7.3
public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
    public List<Bacheo> Bacheos { get; } = [];
}

public class Bacheo
{
    public Guid Id { get; set; }
    public decimal AreaM2 { get; set; }
    public Guid TramoId { get; set; }
    public Tramo Tramo { get; set; } = null!;
}

public class Fila01Context : FilaContext
{
    public override string Caso => "Uno a muchos · Tramo y sus bacheos";
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<Bacheo>().Property(b => b.AreaM2).HasPrecision(7, 2);

        modelBuilder.Entity<Tramo>()
            .HasMany(t => t.Bacheos)
            .WithOne(b => b.Tramo)
            .HasForeignKey(b => b.TramoId);
    }

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila01Context())
        {
            var tramo = new Tramo { Codigo = "RN99990020" };
            tramo.Bacheos.Add(new Bacheo { AreaM2 = 1.80m });
            tramo.Bacheos.Add(new Bacheo { AreaM2 = 0.75m });
            db.Tramos.Add(tramo); // los bacheos entran por la navegación
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila01Context())
        {
            Ayuda.Consulta("Tramos.Include(t => t.Bacheos)", db.Tramos.Include(t => t.Bacheos));
            var tramo = await db.Tramos.Include(t => t.Bacheos).SingleAsync();
            Console.WriteLine($"   leído: {tramo.Codigo} con {tramo.Bacheos.Count} bacheos");
        }
    }
}
