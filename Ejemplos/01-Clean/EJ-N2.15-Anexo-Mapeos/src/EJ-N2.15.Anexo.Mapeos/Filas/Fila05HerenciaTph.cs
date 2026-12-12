using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila05;

// Herencia TPH · Elementos en una tabla · dueño: T-N2.7.4
// El patrón común: todo elemento cuelga de un tramo y ocupa un tramo de progresiva. Tres de los seis
// tipos del caso (bacheo, señal vertical, alcantarilla), con nombres ILUSTRATIVOS. La inspección apunta
// al elemento para mostrar si la base puede tener una clave foránea hacia la jerarquía.
public record Progresiva
{
    public decimal InicioKm { get; init; }
    public decimal FinKm { get; init; }
}

public abstract class Elemento
{
    public Guid Id { get; set; }
    public Guid TramoId { get; set; } // en el caso real, clave foránea al tramo (fila 1)
    public Progresiva Progresiva { get; set; } = new();
    public List<Inspeccion> Inspecciones { get; } = [];
}

public class Bacheo : Elemento { public decimal AreaM2 { get; set; } }

public class SenalVertical : Elemento { public string Leyenda { get; set; } = ""; }

public class Alcantarilla : Elemento { public decimal DiametroM { get; set; } }

public class Inspeccion
{
    public Guid Id { get; set; }
    public DateOnly Fecha { get; set; }
    public Guid ElementoId { get; set; }
    public Elemento Elemento { get; set; } = null!;
}

public class Fila05Context : FilaContext
{
    public override string Caso => "Herencia TPH · Elementos en una tabla";
    public DbSet<Elemento> Elementos => Set<Elemento>();
    public DbSet<Inspeccion> Inspecciones => Set<Inspeccion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // TPH es la estrategia por omisión: no hace falta pedirla. HasDiscriminator elige la columna y sus valores.
        modelBuilder.Entity<Elemento>()
            .HasDiscriminator<string>("Tipo")
            .HasValue<Bacheo>("bacheo")
            .HasValue<SenalVertical>("senal_vertical")
            .HasValue<Alcantarilla>("alcantarilla");
        modelBuilder.Entity<Elemento>().Property<string>("Tipo").HasMaxLength(20);

        // En TPH el objeto de valor se puede usar (en la 10 no se puede con TPT ni TPC: ver Fallas/).
        modelBuilder.Entity<Elemento>().ComplexProperty(e => e.Progresiva, p =>
        {
            p.Property(x => x.InicioKm).HasPrecision(9, 3);
            p.Property(x => x.FinKm).HasPrecision(9, 3);
        });

        modelBuilder.Entity<Bacheo>().Property(b => b.AreaM2).HasPrecision(7, 2);
        modelBuilder.Entity<SenalVertical>().Property(s => s.Leyenda).HasMaxLength(60);
        modelBuilder.Entity<Alcantarilla>().Property(a => a.DiametroM).HasPrecision(4, 2);

        modelBuilder.Entity<Inspeccion>()
            .HasOne(i => i.Elemento)
            .WithMany(e => e.Inspecciones)
            .HasForeignKey(i => i.ElementoId);
    }

    public override async Task DemostrarAsync()
    {
        var tramoId = Guid.NewGuid();
        await using (var db = new Fila05Context())
        {
            var bacheo = new Bacheo { TramoId = tramoId, Progresiva = new() { InicioKm = 3.250m, FinKm = 3.252m }, AreaM2 = 1.80m };
            bacheo.Inspecciones.Add(new Inspeccion { Fecha = new DateOnly(2026, 12, 1) });
            db.Elementos.AddRange(
                bacheo,
                new SenalVertical { TramoId = tramoId, Progresiva = new() { InicioKm = 4.000m, FinKm = 4.000m }, Leyenda = "Curva peligrosa" },
                new Alcantarilla { TramoId = tramoId, Progresiva = new() { InicioKm = 6.100m, FinKm = 6.112m }, DiametroM = 1.20m });
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila05Context())
        {
            Ayuda.Consulta("Elementos (todos los tipos)", db.Elementos);
            Ayuda.Consulta("Elementos.OfType<Bacheo>()", db.Elementos.OfType<Bacheo>());
            var todos = await db.Elementos.OrderBy(e => e.Progresiva.InicioKm).ToListAsync();
            Console.WriteLine($"   leídos: {string.Join(", ", todos.Select(e => e.GetType().Name))}");
        }
        Console.WriteLine("   ¿La base acepta una inspección de un elemento que no existe?");
        await using (var db = new Fila05Context())
        {
            db.Inspecciones.Add(new Inspeccion { Fecha = new DateOnly(2026, 12, 2), ElementoId = Guid.NewGuid() });
            await Ayuda.GuardarAsync(db);
        }
    }
}
