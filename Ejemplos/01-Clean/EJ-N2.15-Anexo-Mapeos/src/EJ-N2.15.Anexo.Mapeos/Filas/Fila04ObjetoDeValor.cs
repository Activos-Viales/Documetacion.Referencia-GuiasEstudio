using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila04;

// Objeto de valor · Progresiva de inicio y fin · dueño: T-N2.1.1
public record Progresiva
{
    public decimal InicioKm { get; init; }
    public decimal FinKm { get; init; }
}

public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
    public Progresiva Progresiva { get; set; } = new();
}

public class Fila04Context : FilaContext
{
    public override string Caso => "Objeto de valor · Progresiva de inicio y fin";
    public DbSet<Tramo> Tramos => Set<Tramo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<Tramo>().ComplexProperty(t => t.Progresiva, p =>
        {
            p.Property(x => x.InicioKm).HasPrecision(9, 3);
            p.Property(x => x.FinKm).HasPrecision(9, 3);
        });
    }

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila04Context())
        {
            db.Tramos.Add(new Tramo { Codigo = "RN99990020", Progresiva = new Progresiva { InicioKm = 0m, FinKm = 12.5m } });
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila04Context())
        {
            Ayuda.Consulta("Tramos.Where(t => t.Progresiva.FinKm > 10)", db.Tramos.Where(t => t.Progresiva.FinKm > 10));
            var tramo = await db.Tramos.SingleAsync();
            Console.WriteLine($"   leído: {tramo.Codigo}, {tramo.Progresiva}");
        }
    }
}
