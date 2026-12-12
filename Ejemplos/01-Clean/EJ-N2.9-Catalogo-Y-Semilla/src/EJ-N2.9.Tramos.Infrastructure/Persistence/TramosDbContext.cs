using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Catalogos;
using Tramos.Infrastructure.Persistence.Semilla;

namespace Tramos.Infrastructure.Persistence;

/// <summary>
/// El contexto de EF Core: las entidades del diccionario (zona, ruta, tramo y bacheo), las tablas del catálogo v1
/// y dónde se lee su configuración.
/// No dice con qué base trabaja: eso lo decide quien lo registra (las opciones que recibe).
/// </summary>
public class TramosDbContext : DbContext
{
    public TramosDbContext(DbContextOptions<TramosDbContext> options) : base(options) { }

    public DbSet<Zona> Zonas => Set<Zona>();

    public DbSet<Ruta> Rutas => Set<Ruta>();

    public DbSet<Tramo> Tramos => Set<Tramo>();

    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    // El catálogo v1: tablas de sólo lectura para la aplicación. Sus filas las carga la migración.
    public DbSet<ValorDeSuperficie> Superficies => Set<ValorDeSuperficie>();

    public DbSet<ValorDeEstadoDeBacheo> EstadosDeBacheo => Set<ValorDeEstadoDeBacheo>();

    public DbSet<TipoDeActivo> TiposDeActivo => Set<TipoDeActivo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Lee todas las clases IEntityTypeConfiguration<T> de este proyecto (carpeta Configurations).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TramosDbContext).Assembly);

        // Los datos iniciales de la red (zonas, rutas y tramos sintéticos). El catálogo se siembra en sus
        // propias configuraciones (carpeta Catalogos).
        RedDeEjemplo.Sembrar(modelBuilder);
    }
}
