using Microsoft.EntityFrameworkCore;
using Tramos.Infrastructure.Persistencia.Configuraciones;

namespace Tramos.Infrastructure.Persistencia;

/// <summary>
/// Contexto de persistencia de la red vial sobre PostgreSQL con PostGIS. El esquema sale sólo de las migraciones.
/// </summary>
public sealed class TramosDbContext(DbContextOptions<TramosDbContext> opciones) : DbContext(opciones)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // La geometría está fuera de alcance, pero el esquema corre sobre la misma base que producción (R-17).
        modelBuilder.HasPostgresExtension("postgis");

        modelBuilder.ApplyConfiguration(new RutaConfiguracion());
        modelBuilder.ApplyConfiguration(new TramoConfiguracion());
        modelBuilder.ApplyConfiguration(new BacheoConfiguracion());
    }
}
