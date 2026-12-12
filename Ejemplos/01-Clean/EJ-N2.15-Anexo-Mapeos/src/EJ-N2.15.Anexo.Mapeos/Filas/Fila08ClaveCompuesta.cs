using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos.Fila08;

// Clave compuesta · Valor de catálogo por catálogo y código · dueño: T-N2.1.4
public class ValorDeCatalogo
{
    public string Catalogo { get; set; } = "";
    public string Codigo { get; set; } = "";
    public string Descripcion { get; set; } = "";
}

public class Fila08Context : FilaContext
{
    public override string Caso => "Clave compuesta · Valor de catálogo por catálogo y código";
    public DbSet<ValorDeCatalogo> Valores => Set<ValorDeCatalogo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ValorDeCatalogo>().HasKey(v => new { v.Catalogo, v.Codigo });
        modelBuilder.Entity<ValorDeCatalogo>().Property(v => v.Catalogo).HasMaxLength(30);
        modelBuilder.Entity<ValorDeCatalogo>().Property(v => v.Codigo).HasMaxLength(10);
        modelBuilder.Entity<ValorDeCatalogo>().Property(v => v.Descripcion).HasMaxLength(100);
    }

    public override async Task DemostrarAsync()
    {
        await using (var db = new Fila08Context())
        {
            db.Valores.AddRange(
                new ValorDeCatalogo { Catalogo = "superficie", Codigo = "PAV", Descripcion = "Pavimentada" },
                new ValorDeCatalogo { Catalogo = "estado_bacheo", Codigo = "PAV", Descripcion = "Pavimento reparado" });
            await db.SaveChangesAsync();
            Console.WriteLine("   el mismo código «PAV» en dos catálogos: guardado");
        }
        Console.WriteLine("   ¿Y el mismo catálogo con el mismo código otra vez? (contexto nuevo)");
        await using (var db = new Fila08Context())
        {
            db.Valores.Add(new ValorDeCatalogo { Catalogo = "superficie", Codigo = "PAV", Descripcion = "Otra" });
            await Ayuda.GuardarAsync(db);
        }
    }
}
