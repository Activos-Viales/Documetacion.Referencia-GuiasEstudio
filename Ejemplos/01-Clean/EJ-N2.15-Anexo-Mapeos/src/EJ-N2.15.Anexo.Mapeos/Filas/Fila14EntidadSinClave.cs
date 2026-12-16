using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila14;

// Entidad sin clave · Lo que devuelve una función de la base · dueño: T-N2.7.6
public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
    public List<Bacheo> Bacheos { get; } = [];
}

public class Bacheo
{
    public Guid Id { get; set; }
    public decimal InicioKm { get; set; }
    public decimal AreaM2 { get; set; }
    public Guid TramoId { get; set; }
}

/// <summary>Una fila de lo que devuelve la función bacheos_de_tramo: se lee, no se sigue ni se guarda.</summary>
public class BacheoDeTramo
{
    public Guid BacheoId { get; set; }
    public decimal InicioKm { get; set; }
    public decimal AreaM2 { get; set; }
}

public class Fila14Context : FilaContext
{
    public override string Caso => "Entidad sin clave · Lo que devuelve una función de la base";
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();
    public DbSet<BacheoDeTramo> BacheosDeTramo => Set<BacheoDeTramo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tramo>().Property(t => t.Codigo).HasMaxLength(10);
        modelBuilder.Entity<Bacheo>().Property(b => b.InicioKm).HasPrecision(9, 3);
        modelBuilder.Entity<Bacheo>().Property(b => b.AreaM2).HasPrecision(7, 2);
        modelBuilder.Entity<Tramo>().HasMany(t => t.Bacheos).WithOne().HasForeignKey(b => b.TramoId);

        // Sin clave: EF la lee y no la sigue. Con sólo HasNoKey(), «migrations add» le crea una tabla
        // (Fallas/FallaEntidadSinClave.cs); ExcludeFromMigrations la deja fuera de la migración.
        modelBuilder.Entity<BacheoDeTramo>()
            .HasNoKey()
            .ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations());
        modelBuilder.Entity<BacheoDeTramo>().Property(b => b.InicioKm).HasPrecision(9, 3);
        modelBuilder.Entity<BacheoDeTramo>().Property(b => b.AreaM2).HasPrecision(7, 2);
    }

    public override async Task DemostrarAsync()
    {
        Guid tramoId;
        await using (var db = new Fila14Context())
        {
            var tramo = new Tramo { Codigo = "RN99990020" };
            tramo.Bacheos.Add(new Bacheo { InicioKm = 3.250m, AreaM2 = 1.80m });
            tramo.Bacheos.Add(new Bacheo { InicioKm = 5.400m, AreaM2 = 0.75m });
            db.Tramos.Add(tramo);
            db.Tramos.Add(new Tramo { Codigo = "RN99990030", Bacheos = { new Bacheo { InicioKm = 1.000m, AreaM2 = 2.00m } } });
            await db.SaveChangesAsync();
            tramoId = tramo.Id;
        }
        await using (var db = new Fila14Context())
        {
            var conexion = db.Database.GetDbConnection();
            await db.Database.OpenConnectionAsync();
            var tablas = await Ayuda.FilasAsync(conexion,
                "SELECT count(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'BacheosDeTramo'");
            Console.WriteLine($"   tablas \"BacheosDeTramo\" en la base: {tablas[0][0]}");
            foreach (var f in await Ayuda.FilasAsync(conexion,
                "SELECT p.proname || '(' || pg_get_function_arguments(p.oid) || ') → ' || pg_get_function_result(p.oid) FROM pg_proc p JOIN pg_namespace n ON n.oid = p.pronamespace WHERE n.nspname = 'public' AND p.proname = 'bacheos_de_tramo'"))
                Console.WriteLine($"   función en la base: {f[0]}");
            await db.Database.CloseConnectionAsync();

            // El texto interpolado viaja como parámetro; el Where de LINQ se compone encima.
            var consulta = db.BacheosDeTramo
                .FromSql($"SELECT * FROM bacheos_de_tramo({tramoId})")
                .Where(b => b.AreaM2 > 1m);
            Ayuda.Consulta("BacheosDeTramo.FromSql($\"SELECT * FROM bacheos_de_tramo({tramoId})\").Where(b => b.AreaM2 > 1)", consulta);
            foreach (var b in await consulta.ToListAsync())
                Console.WriteLine($"   leído: km {b.InicioKm}, {b.AreaM2} m²");
            Console.WriteLine($"   todos los del tramo: {await db.BacheosDeTramo.FromSql($"SELECT * FROM bacheos_de_tramo({tramoId})").CountAsync()}");
            Console.WriteLine($"   entidades seguidas después de leer: {db.ChangeTracker.Entries().Count()}");
        }
    }
}
