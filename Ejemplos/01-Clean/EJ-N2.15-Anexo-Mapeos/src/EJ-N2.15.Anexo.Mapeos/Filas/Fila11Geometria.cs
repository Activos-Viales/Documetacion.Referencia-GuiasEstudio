using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace Anexo.Mapeos.Fila11;

// Geometría · Línea del tramo · dueño: T-N2.2.3
// SRID 4326 ILUSTRATIVO: el sistema de referencia del caso todavía no está decidido. Coordenadas inventadas.
public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
    public LineString Linea { get; set; } = null!;
    public Geometry? Referencia { get; set; } // sin tipo declarado: para comparar
}

public class Fila11Context : FilaContext
{
    public const int Srid = 4326;

    public override string Caso => "Geometría · Línea del tramo";
    public DbSet<Tramo> Tramos => Set<Tramo>();

    protected override void ConfigurarNpgsql(NpgsqlDbContextOptionsBuilder npgsql) => npgsql.UseNetTopologySuite();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<Tramo>().Property(t => t.Linea).HasColumnType($"geometry(LineString, {Srid})");
    }

    private static LineString Linea(int srid) => new([new Coordinate(-60.700, -31.600), new Coordinate(-60.650, -31.580)]) { SRID = srid };

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila11Context())
        {
            db.Tramos.Add(new Tramo { Codigo = "RN99990020", Linea = Linea(Srid), Referencia = new Point(-60.680, -31.590) { SRID = Srid } });
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila11Context())
        {
            var tramo = await db.Tramos.SingleAsync();
            Console.WriteLine($"   leído: {tramo.Codigo}, {tramo.Linea.AsText()} (SRID {tramo.Linea.SRID}); referencia {tramo.Referencia?.AsText()}");
        }
        Console.WriteLine("   ¿La base acepta una línea sin SRID (0) en la columna declarada con 4326?");
        await using (var db = new Fila11Context())
        {
            db.Tramos.Add(new Tramo { Codigo = "RN99990030", Linea = Linea(0) });
            await Ayuda.GuardarAsync(db);
        }
        Console.WriteLine("   ¿Y un polígono en la columna sin tipo declarado?");
        await using (var db = new Fila11Context())
        {
            var poligono = new Polygon(new LinearRing([
                new Coordinate(-60.70, -31.60), new Coordinate(-60.69, -31.60),
                new Coordinate(-60.69, -31.59), new Coordinate(-60.70, -31.60)])) { SRID = Srid };
            db.Tramos.Add(new Tramo { Codigo = "RN99990040", Linea = Linea(Srid), Referencia = poligono });
            await Ayuda.GuardarAsync(db);
        }
    }
}
