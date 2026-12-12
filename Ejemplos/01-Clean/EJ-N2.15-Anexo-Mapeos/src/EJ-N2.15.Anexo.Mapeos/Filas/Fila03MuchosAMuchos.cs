using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila03;

// Muchos a muchos · Tramos y campañas · dueño: T-N2.7.3
public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
    public List<Campania> Campanias { get; } = [];
}

public class Campania
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = "";
    public List<Tramo> Tramos { get; } = [];
}

public class Fila03Context : FilaContext
{
    public override string Caso => "Muchos a muchos · Tramos y campañas";
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Campania> Campanias => Set<Campania>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<Campania>().Property(c => c.Nombre).HasMaxLength(60);

        // Sin clase para la tabla de unión: EF la crea y la oculta.
        modelBuilder.Entity<Tramo>()
            .HasMany(t => t.Campanias)
            .WithMany(c => c.Tramos);
    }

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila03Context())
        {
            var union = db.Model.GetEntityTypes().Single(e => e.HasSharedClrType);
            Console.WriteLine($"   la entidad de unión que EF arma sola: «{union.Name}», tipo {union.ClrType.Name}");

            var campania = new Campania { Nombre = "Relevamiento de otoño" };
            campania.Tramos.Add(new Tramo { Codigo = "RN99990020" });
            campania.Tramos.Add(new Tramo { Codigo = "RN99990030" });
            db.Campanias.Add(campania);
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila03Context())
        {
            var campania = await db.Campanias.Include(c => c.Tramos).SingleAsync();
            Console.WriteLine($"   leída: «{campania.Nombre}» con {campania.Tramos.Count} tramos");
        }
    }
}
