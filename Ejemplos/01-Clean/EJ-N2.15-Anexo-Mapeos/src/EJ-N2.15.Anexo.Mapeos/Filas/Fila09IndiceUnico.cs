using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila09;

// Índice único · Código del tramo · dueño: T-N2.1.4
public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
}

public class Fila09Context : FilaContext
{
    public override string Caso => "Índice único · Código del tramo";
    public DbSet<Tramo> Tramos => Set<Tramo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<Tramo>().HasIndex(t => t.Codigo).IsUnique();
    }

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila09Context())
        {
            db.Tramos.Add(new Tramo { Codigo = "RN99990020" });
            await db.SaveChangesAsync();
        }
        Console.WriteLine("   ¿La base acepta un segundo tramo con el mismo código? (contexto nuevo)");
        await using (var db = new Fila09Context())
        {
            db.Tramos.Add(new Tramo { Codigo = "RN99990020" });
            await Ayuda.GuardarAsync(db);
        }
    }
}
