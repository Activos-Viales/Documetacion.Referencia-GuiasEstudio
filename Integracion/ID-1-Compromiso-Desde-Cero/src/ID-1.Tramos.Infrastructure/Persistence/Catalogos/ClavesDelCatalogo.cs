using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Catalogos;

// Propio de ID-1 (I5): las claves foráneas de la superficie del tramo y del estado del bacheo a su fila del catálogo
// v1. Son las mismas líneas que la configuración del tramo y la del bacheo de EJ-N2.I (que las trae de EJ-N2.9),
// aparte porque ID-1 compila por su ruta otras configuraciones del tramo (EJ-N3.15) y del bacheo (EJ-N4.20), que no
// las tienen. EF Core junta las dos configuraciones de cada entidad: el contexto lee todas las del proyecto.
// Así la base tiene la lista cerrada de valores, con su nombre legible, y rechaza lo que no está en ella también si
// llega por fuera de la aplicación (QGIS, una consulta a mano). Restrict: un valor en uso no se borra del catálogo.

/// <summary>La superficie del tramo apunta a su fila de la tabla «Superficies».</summary>
public class SuperficieDelTramoEnElCatalogo : IEntityTypeConfiguration<Tramo>
{
    public void Configure(EntityTypeBuilder<Tramo> builder) =>
        builder.HasOne<ValorDeSuperficie>()
            .WithMany()
            .HasForeignKey(t => t.Superficie)
            .OnDelete(DeleteBehavior.Restrict);
}

/// <summary>El estado del bacheo apunta a su fila de la tabla «EstadosDeBacheo».</summary>
public class EstadoDelBacheoEnElCatalogo : IEntityTypeConfiguration<Bacheo>
{
    public void Configure(EntityTypeBuilder<Bacheo> builder) =>
        builder.HasOne<ValorDeEstadoDeBacheo>()
            .WithMany()
            .HasForeignKey(b => b.Estado)
            .OnDelete(DeleteBehavior.Restrict);
}
