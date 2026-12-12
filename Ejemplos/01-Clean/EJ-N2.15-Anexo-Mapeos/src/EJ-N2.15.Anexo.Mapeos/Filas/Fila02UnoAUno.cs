using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila02;

// Uno a uno · Tramo y su ficha de superficie · dueño: T-N2.7.3
public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
    public FichaDeTramo? Ficha { get; set; }
}

public class FichaDeTramo
{
    public Guid Id { get; set; }
    public string Superficie { get; set; } = "";
    public decimal AnchoM { get; set; }
    public Guid TramoId { get; set; }
    public Tramo Tramo { get; set; } = null!;
}

public class Fila02Context : FilaContext
{
    public override string Caso => "Uno a uno · Tramo y su ficha de superficie";
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<FichaDeTramo> Fichas => Set<FichaDeTramo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<FichaDeTramo>().Property(f => f.Superficie).HasMaxLength(20);
        modelBuilder.Entity<FichaDeTramo>().Property(f => f.AnchoM).HasPrecision(5, 2);

        modelBuilder.Entity<Tramo>()
            .HasOne(t => t.Ficha)
            .WithOne(f => f.Tramo)
            .HasForeignKey<FichaDeTramo>(f => f.TramoId);
    }

    public override async Task DemostrarAsync()
    {
        Guid tramoId;
        await using (var db = new Fila02Context())
        {
            var tramo = new Tramo { Codigo = "RN99990020", Ficha = new FichaDeTramo { Superficie = "Pavimentada", AnchoM = 7.30m } };
            db.Tramos.Add(tramo);
            await db.SaveChangesAsync();
            tramoId = tramo.Id;
        }
        Console.WriteLine("   ¿La base acepta una segunda ficha para el mismo tramo? (contexto nuevo, sin leer la primera)");
        await using (var db = new Fila02Context())
        {
            db.Fichas.Add(new FichaDeTramo { Superficie = "Ripio", AnchoM = 6.00m, TramoId = tramoId });
            await Ayuda.GuardarAsync(db);
        }
    }
}
