using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila12;

// Filtro global · Baja lógica · dueño: T-N2.5.2
public class Bacheo
{
    public Guid Id { get; set; }
    public decimal AreaM2 { get; set; }
    public bool DadoDeBaja { get; set; }
}

public class Fila12Context : FilaContext
{
    public override string Caso => "Filtro global · Baja lógica";
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bacheo>().Property(b => b.AreaM2).HasPrecision(7, 2);
        modelBuilder.Entity<Bacheo>().HasQueryFilter(b => !b.DadoDeBaja);
    }

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila12Context())
        {
            db.Bacheos.AddRange(new Bacheo { AreaM2 = 1.80m }, new Bacheo { AreaM2 = 0.75m, DadoDeBaja = true });
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila12Context())
        {
            Ayuda.Consulta("Bacheos (con el filtro)", db.Bacheos);
            Ayuda.Consulta("Bacheos.IgnoreQueryFilters()", db.Bacheos.IgnoreQueryFilters());
            Console.WriteLine($"   con el filtro: {await db.Bacheos.CountAsync()} bacheos; sin el filtro: {await db.Bacheos.IgnoreQueryFilters().CountAsync()}");
            Console.WriteLine($"   lo que ve quien lee la tabla directo (QGIS): {await Ayuda.EscalarAsync(db, "select count(*) from \"Bacheos\"")} filas");
        }
    }
}
