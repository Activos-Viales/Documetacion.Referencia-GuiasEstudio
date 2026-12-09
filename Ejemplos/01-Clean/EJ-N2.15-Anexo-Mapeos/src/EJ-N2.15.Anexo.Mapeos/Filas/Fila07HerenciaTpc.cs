using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila07;

// Herencia TPC · Una tabla por tipo concreto · dueño: T-N2.7.4
// La misma jerarquía que la fila 5, con la progresiva en columnas propias: en EF Core 10 un objeto de
// valor (ComplexProperty) no se puede usar con TPT ni con TPC (la prueba está en Fallas/).
public abstract class Elemento
{
    public Guid Id { get; set; }
    public Guid TramoId { get; set; } // en el caso real, clave foránea al tramo (fila 1)
    public decimal ProgresivaInicioKm { get; set; }
    public decimal ProgresivaFinKm { get; set; }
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

public class Fila07Context : FilaContext
{
    public override string Caso => "Herencia TPC · Una tabla por tipo concreto";
    public DbSet<Elemento> Elementos => Set<Elemento>();
    public DbSet<Inspeccion> Inspecciones => Set<Inspeccion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Elemento>().UseTpcMappingStrategy();
        modelBuilder.Entity<Elemento>().Property(e => e.ProgresivaInicioKm).HasPrecision(9, 3);
        modelBuilder.Entity<Elemento>().Property(e => e.ProgresivaFinKm).HasPrecision(9, 3);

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
        await using (var db = new Fila07Context())
        {
            var bacheo = new Bacheo { TramoId = tramoId, ProgresivaInicioKm = 3.250m, ProgresivaFinKm = 3.252m, AreaM2 = 1.80m };
            bacheo.Inspecciones.Add(new Inspeccion { Fecha = new DateOnly(2026, 12, 1) });
            db.Elementos.AddRange(
                bacheo,
                new SenalVertical { TramoId = tramoId, ProgresivaInicioKm = 4.000m, ProgresivaFinKm = 4.000m, Leyenda = "Curva peligrosa" },
                new Alcantarilla { TramoId = tramoId, ProgresivaInicioKm = 6.100m, ProgresivaFinKm = 6.112m, DiametroM = 1.20m });
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila07Context())
        {
            Ayuda.Consulta("Elementos (todos los tipos)", db.Elementos);
            Ayuda.Consulta("Elementos.OfType<Bacheo>()", db.Elementos.OfType<Bacheo>());
            var todos = await db.Elementos.OrderBy(e => e.ProgresivaInicioKm).ToListAsync();
            Console.WriteLine($"   leídos: {string.Join(", ", todos.Select(e => e.GetType().Name))}");
        }
        Console.WriteLine("   ¿La base acepta una inspección de un elemento que no existe?");
        await using (var db = new Fila07Context())
        {
            db.Inspecciones.Add(new Inspeccion { Fecha = new DateOnly(2026, 12, 2), ElementoId = Guid.NewGuid() });
            await Ayuda.GuardarAsync(db);
        }
    }
}
