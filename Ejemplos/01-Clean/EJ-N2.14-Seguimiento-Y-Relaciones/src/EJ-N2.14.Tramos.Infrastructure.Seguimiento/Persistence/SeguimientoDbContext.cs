using Microsoft.EntityFrameworkCore;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence;

/// <summary>
/// El contexto de EJ-N2.7 más los bacheos. Hereda de TramosDbContext: zona, ruta y tramo, con sus
/// configuraciones, vienen de allí sin copiarlos; este contexto suma el bacheo y su configuración.
/// Recibe las opciones del contexto base (DbContextOptions&lt;TramosDbContext&gt;) porque el
/// constructor de TramosDbContext sólo acepta ésas.
/// </summary>
public class SeguimientoDbContext(DbContextOptions<TramosDbContext> options) : TramosDbContext(options)
{
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // zona, ruta y tramo (EJ-N2.7)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SeguimientoDbContext).Assembly); // el bacheo
    }
}
