using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila15;

// Función mapeada · El área bacheada de un tramo, calculada en la base · dueño: T-N2.7.6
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
}

public class Fila15Context : FilaContext
{
    public override string Caso => "Función mapeada · El área bacheada de un tramo, calculada en la base";
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    /// <summary>
    /// La función area_bacheada_m2 de la base, para usarla dentro de una consulta de LINQ.
    /// No tiene cuerpo en C#: EF la traduce a SQL; llamada fuera de una consulta, falla.
    /// </summary>
    public static decimal AreaBacheadaM2(Guid tramoId) => throw new NotSupportedException("Sólo dentro de una consulta de LINQ.");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<Bacheo>().Property(b => b.AreaM2).HasPrecision(7, 2);
        modelBuilder.Entity<Tramo>().HasMany(t => t.Bacheos).WithOne().HasForeignKey(b => b.TramoId);

        // La función la crea la migración (migrationBuilder.Sql); aquí sólo se dice cómo se llama.
        modelBuilder.HasDbFunction(typeof(Fila15Context).GetMethod(nameof(AreaBacheadaM2))!)
            .HasName("area_bacheada_m2");
    }

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila15Context())
        {
            var tramo = new Tramo { Codigo = "RN99990020" };
            tramo.Bacheos.Add(new Bacheo { AreaM2 = 1.80m });
            tramo.Bacheos.Add(new Bacheo { AreaM2 = 0.75m });
            db.Tramos.Add(tramo);
            db.Tramos.Add(new Tramo { Codigo = "RN99990030" });
            await db.SaveChangesAsync();
        }
        await using (var db = new Fila15Context())
        {
            var conexion = db.Database.GetDbConnection();
            await db.Database.OpenConnectionAsync();
            foreach (var f in await Ayuda.FilasAsync(conexion,
                "SELECT p.proname || '(' || pg_get_function_arguments(p.oid) || ') → ' || pg_get_function_result(p.oid) FROM pg_proc p JOIN pg_namespace n ON n.oid = p.pronamespace WHERE n.nspname = 'public' AND p.proname = 'area_bacheada_m2'"))
                Console.WriteLine($"   función en la base: {f[0]}");
            await db.Database.CloseConnectionAsync();

            var consulta = db.Tramos
                .OrderBy(t => t.Codigo)
                .Select(t => new { t.Codigo, AreaM2 = AreaBacheadaM2(t.Id) });
            Ayuda.Consulta("Tramos.Select(t => new { t.Codigo, AreaM2 = AreaBacheadaM2(t.Id) })", consulta);
            foreach (var fila in await consulta.ToListAsync())
                Console.WriteLine($"   leído: {fila.Codigo}, {fila.AreaM2} m²");
            try
            {
                AreaBacheadaM2(Guid.Empty);
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"   llamada fuera de LINQ: {ex.GetType().Name}: {ex.Message}");
            }
        }
    }
}
