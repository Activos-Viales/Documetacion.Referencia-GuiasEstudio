using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila13;

// Proyección a DTO · Tramo que devuelve la API · dueño: T-N3.1.5
public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
    public decimal ProgresivaInicioKm { get; set; }
    public decimal ProgresivaFinKm { get; set; }
    public decimal CostoInternoPorKm { get; set; } // un dato que la API no publica
}

/// <summary>Lo que la API devuelve: decidido campo por campo.</summary>
public record TramoResponse(string Codigo, decimal LongitudKm);

public class Fila13Context : FilaContext
{
    public override string Caso => "Proyección a DTO · Tramo que devuelve la API";
    public DbSet<Tramo> Tramos => Set<Tramo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<Tramo>().Property(t => t.ProgresivaInicioKm).HasPrecision(9, 3);
        modelBuilder.Entity<Tramo>().Property(t => t.ProgresivaFinKm).HasPrecision(9, 3);
        modelBuilder.Entity<Tramo>().Property(t => t.CostoInternoPorKm).HasPrecision(12, 2);
    }

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila13Context())
        {
            db.Tramos.Add(new Tramo { Codigo = "RN99990020", ProgresivaInicioKm = 0m, ProgresivaFinKm = 12.5m, CostoInternoPorKm = 1500000m });
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila13Context())
        {
            Ayuda.Consulta("Tramos (la entidad entera)", db.Tramos);
            var proyeccion = db.Tramos.Select(t => new TramoResponse(t.Codigo, t.ProgresivaFinKm - t.ProgresivaInicioKm));
            Ayuda.Consulta("Tramos.Select(t => new TramoResponse(…))", proyeccion);
            var respuesta = await proyeccion.SingleAsync();
            Console.WriteLine($"   leído: {respuesta}");
            Console.WriteLine($"   entidades seguidas después de proyectar: {db.ChangeTracker.Entries().Count()}");
        }
    }
}
